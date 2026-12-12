# MedGroup - Gestão de Contatos

**Cauã Gomes de Holanda | Clean Code e Padrões de Projeto | 26E4_3**

Gestão de contatos com análise por IA gratuita, consultas em linguagem natural e auditoria transacional. A solução, os projetos e namespaces usam somente o nome MedGroup. O projeto-base da outra pasta foi preservado.

## Executar e abrir o Swagger

Requisito: SDK compatível com .NET 8. Não é necessário instalar um servidor de banco: SQLite em arquivo é o padrão.

```powershell
# Na raiz do projeto:
powershell -File tools/configurar_local.ps1
dotnet restore src/MedGroup.sln
dotnet run --project src/MedGroup --no-launch-profile --urls http://localhost:5187
```

Abra **http://localhost:5187/swagger**. Clique em **Authorize** e cole o valor de `Usuarios[0].Chave` de `src/MedGroup/appsettings.Local.json`. Esta é a chave individual do usuário, NÃO a chave OpenRouter. Há duas identidades locais para demonstrar alterações feitas por pessoas diferentes.

Nesta pasta, a configuração local já foi preparada com a chave OpenRouter fornecida e duas chaves individuais. O script não sobrescreve um arquivo existente. No pacote atualizado, a configuração local e uma cópia consistente do banco foram incluídas por solicitação expressa do autor.

`appsettings.json` contém opções públicas e valores vazios para credenciais. `appsettings.Local.json` é carregado pela aplicação, incluído no pacote para GitHub por solicitação expressa do autor. Variáveis de ambiente podem sobrescrever os valores, por exemplo `OpenRouter__ApiKey`.

## Cadastro e gestão

```json
{
  "primeiroNome": "Maria",
  "sobrenome": "Silva",
  "dataNascimento": "1990-05-15",
  "sexo": "F"
}
```

| Operação | Rota |
|---|---|
| Cadastrar | POST /api/contatos |
| Listar ativos | GET /api/contatos |
| Obter ativo ou inativo | GET /api/contatos/{id} |
| Editar ativo | PUT /api/contatos/{id} |
| Alternar status | PATCH /api/contatos/{id}/status |
| Excluir | DELETE /api/contatos/{id} |

Nome e sobrenome: 2 a 50 caracteres após trim. Nascimento não futuro e idade mínima de 18 anos. O contato começa ativo. Inativos devem ser reativados antes da edição. Uma edição inválida não altera parcialmente a entidade.

## Auditoria completa de alterações

O usuário é identificado pela chave individual da requisição, sem aceitar um nome arbitrário em `X-Usuario`. Os eventos são `Cadastro`, `Alteracao`, `Ativacao`, `Desativacao` e `Exclusao`.

Cada registro guarda Id, ContatoId, Usuario, DataHoraUtc, Operacao, DadosAnteriores e DadosPosteriores. Os snapshots são JSON completo dos campos do contato. Cadastro tem estado anterior nulo; exclusão tem estado posterior nulo. O histórico permanece após a exclusão e não pode ser editado pela API.

Contato e auditoria são gravados na mesma transação serializável. Uma falha de auditoria desfaz a alteração. Não são criados eventos para leitura, requisições rejeitadas ou gravações sem mudança. Não há reconstrução fictícia de eventos anteriores à implantação, nem proteção criptográfica contra administradores do banco.

- **GET /api/auditoria**: filtros na URL.
- **POST /api/auditoria/consultar**: os mesmos filtros no corpo.

```json
{
  "dataInicio": "2026-12-01",
  "dataFim": "2026-12-02",
  "pagina": 1,
  "tamanhoPagina": 50
}
```

Datas opcionais e inclusivas, interpretadas em **UTC**. Sem datas, todo o período. Ordenação sempre por DataHoraUtc decrescente e depois Id decrescente. Também aceita `contatoId` e `usuario`. A paginação inicia em 1; tamanho de 1 a 200. Retorna `total` e `registros`. Intervalo invertido ou paginação inválida retorna 400. GET não usa corpo porque navegadores/Swagger não o suportam de forma interoperável; use POST para o corpo JSON.

## Inteligência artificial gratuita

- **GET /api/ia/indicadores**: total, ativos, inativos, idade média, distribuição por idade e sexo. Calculado localmente sobre toda a base atual, sem chamada externa.
- **POST /api/ia/relatorios**: gera e armazena relatório com padrões, indicadores, recomendações e limitações. Envia apenas estatísticas agregadas ao OpenRouter.
- **POST /api/ia/consultas**: interpreta uma pergunta e filtra os contatos localmente.

```json
{
  "pergunta": "Busque contatos ativos entre 30 e 45 anos",
  "pagina": 1,
  "tamanhoPagina": 50
}
```

A resposta inclui filtro interpretado, total encontrado, página de contatos reais, modelo e Id da análise. A IA recebe a pergunta, não os contatos do banco. A aplicação valida o JSON e aplica apenas filtros permitidos, sem executar SQL gerado pelo modelo. Nome (contém texto), sexo, ativo e intervalo de idade são suportados com AND. Cidade, profissão, saúde, expressões OR e outros atributos não são suportados. Confira o filtro retornado: a IA pode interpretar mal uma pergunta.

O código fixa **openrouter/free** e **provider.max_price.prompt/completion = 0**. Não há fallback pago nem seleção de modelo pelo usuário. A chave é usada apenas para autenticação no OpenRouter. O modelo efetivo pode variar conforme a disponibilidade gratuita.

429 indica cota gratuita; 503 indica configuração/indisponibilidade; 504 indica timeout; 502 indica resposta inválida ou truncada. Não se substitui uma falha por uma resposta fictícia. Recomendações são sugestões e precisam de revisão humana. Relatórios descrevem a fotografia atual da base, não inferem automaticamente tendências temporais.


### Histórico de análises por período

- **GET /api/ia/historico**
- **POST /api/ia/historico/consultar**

Aceitam o mesmo intervalo e paginação exemplificados acima e o filtro `usuario`. `contatoId` é rejeitado para este histórico. Ordenação do mais novo para o mais antigo. Os registros preservam tipo, autor, horário UTC, modelo, entrada e resultado. Relatórios preservam também os indicadores; consultas guardam o filtro interpretado e a contagem do momento da busca.

## Banco de dados

SQLite cria `medgroup.db` na pasta de execução da aplicação no primeiro início. Não apaga nem reinicializa um arquivo existente. O uso de `EnsureCreated` é destinado à demonstração local; atualizações futuras de um SQLite já implantado exigem estratégia de migração própria, sem excluir dados.

SQL Server permanece opcional. Configure `Database:Provider = SqlServer` e `ConnectionStrings:SqlServer`. A migration adicional `AuditoriaEInteligencia` adiciona as tabelas de histórico sem substituir a tabela de contatos.

```powershell
cd src
dotnet tool restore
dotnet ef database update --project MedGroup.Infra --startup-project MedGroup
```

A factory de design usa SQL Server para gerar/aplicar migrations. O SQLite usa a criação inicial automática. O provedor SQL Server não foi homologado nesta revisão; SQLite foi testado com CRUD real. O CRM opcional continua disponível em `POST /api/contatos/{id}/exportacao`, mediante `Crm:BaseUrl`, e foi verificado com transporte simulado.

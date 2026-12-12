using MedGroup.DomainModel.Exceptions;

namespace MedGroup.DomainModel.Inteligencia;

public sealed class FiltroContatoIA
{
    public string? Nome { get; set; }
    public string? Sexo { get; set; }
    public bool? Ativo { get; set; }
    public int? IdadeMinima { get; set; }
    public int? IdadeMaxima { get; set; }
    public bool Todos { get; set; }
    public string? NaoSuportado { get; set; }

    public void Validar()
    {
        if (!string.IsNullOrWhiteSpace(NaoSuportado))
            throw new RegraNegocioException("Consulta não suportada: " + NaoSuportado);
        if (IdadeMinima is < 18 or > 150 || IdadeMaxima is < 18 or > 150 || IdadeMinima > IdadeMaxima)
            throw new RegraNegocioException("O intervalo de idade deve estar entre 18 e 150 anos.");
        if (Sexo is not null && Sexo.Length != 1)
            throw new RegraNegocioException("Sexo deve ser um caractere cadastrado.");
        if (Nome is not null && (string.IsNullOrWhiteSpace(Nome) || Nome.Length > 100))
            throw new RegraNegocioException("Informe um nome de busca com 1 a 100 caracteres.");
        if (!Todos && Nome is null && Sexo is null && Ativo is null && IdadeMinima is null && IdadeMaxima is null)
            throw new RegraNegocioException("Especifique nome, sexo, estado ou faixa de idade.");
    }
}

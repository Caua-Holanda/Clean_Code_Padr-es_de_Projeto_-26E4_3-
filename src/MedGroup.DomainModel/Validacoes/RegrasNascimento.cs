namespace MedGroup.DomainModel.Validacoes;

public static class RegrasNascimento
{
    public static RegraNascimento Criar()
    {
        return new DataNaoFutura(new IdadeSuperiorAUmAno(new Maioridade()));
    }
}

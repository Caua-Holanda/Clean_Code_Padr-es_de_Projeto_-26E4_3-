using MedGroup.DomainModel.Entities;
using MedGroup.DomainModel.Inteligencia;

namespace MedGroup.DomainService.Inteligencia;

public sealed class FiltroLocalContatos
{
    private readonly FiltroContatoIA _filtro;
    private readonly DateTime _hoje;

    public FiltroLocalContatos(FiltroContatoIA filtro, DateTime hoje)
    {
        filtro.Validar();
        _filtro = filtro;
        _hoje = hoje;
    }

    public bool Corresponde(Contato contato)
    {
        var idade = EstatisticasContatos.Idade(contato.DataNascimento, _hoje);
        return (_filtro.Ativo is null || contato.Ativo == _filtro.Ativo)
            && (_filtro.IdadeMinima is null || idade >= _filtro.IdadeMinima)
            && (_filtro.IdadeMaxima is null || idade <= _filtro.IdadeMaxima)
            && (_filtro.Sexo is null || contato.Sexo.ToString().Equals(_filtro.Sexo, StringComparison.OrdinalIgnoreCase))
            && (_filtro.Nome is null || contato.NomeCompleto.ToString().Contains(_filtro.Nome, StringComparison.OrdinalIgnoreCase));
    }
}

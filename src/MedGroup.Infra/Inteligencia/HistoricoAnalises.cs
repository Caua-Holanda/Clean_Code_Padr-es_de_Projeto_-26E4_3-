using Microsoft.EntityFrameworkCore;
using MedGroup.DomainModel.Auditoria;
using MedGroup.DomainModel.Inteligencia;
using MedGroup.DomainModel.Interfaces.Integracoes;

namespace MedGroup.Infra.Inteligencia;

public sealed class HistoricoAnalises : IHistoricoAnalises
{
    private readonly MedGroupDbContext _contexto;

    public HistoricoAnalises(MedGroupDbContext contexto) => _contexto = contexto;

    public async Task Salvar(RegistroAnalise registro)
    {
        _contexto.Analises.Add(registro);
        await _contexto.SaveChangesAsync();
    }

    public async Task<PaginaAnalises> Consultar(FiltroAuditoria filtro)
    {
        filtro.Validar();
        if (filtro.ContatoId.HasValue)
            throw new MedGroup.DomainModel.Exceptions.RegraNegocioException("Relatórios não são filtrados por ContatoId.");
        var consulta = Filtrar(filtro);
        var total = await consulta.CountAsync();
        var registros = await consulta.OrderByDescending(item => item.DataHoraUtc).ThenByDescending(item => item.Id)
            .Skip((filtro.Pagina - 1) * filtro.TamanhoPagina).Take(filtro.TamanhoPagina).ToListAsync();
        return new PaginaAnalises(total, registros);
    }

    private IQueryable<RegistroAnalise> Filtrar(FiltroAuditoria filtro)
    {
        var consulta = _contexto.Analises.AsNoTracking();
        if (filtro.DataInicio.HasValue)
            consulta = consulta.Where(item => item.DataHoraUtc >= filtro.DataInicio.Value.ToDateTime(TimeOnly.MinValue));
        if (filtro.DataFim.HasValue)
            consulta = consulta.Where(item => item.DataHoraUtc < filtro.DataFim.Value.AddDays(1).ToDateTime(TimeOnly.MinValue));
        if (!string.IsNullOrWhiteSpace(filtro.Usuario))
            consulta = consulta.Where(item => item.Usuario == filtro.Usuario);

        return consulta;
    }
}

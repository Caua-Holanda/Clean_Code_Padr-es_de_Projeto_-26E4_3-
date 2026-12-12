using Microsoft.EntityFrameworkCore;
using MedGroup.DomainModel.Auditoria;
using MedGroup.DomainModel.Interfaces.Auditoria;

namespace MedGroup.Infra.Auditoria;

public sealed class ConsultaAuditoria : IConsultaAuditoria
{
    private readonly MedGroupDbContext _contexto;

    public ConsultaAuditoria(MedGroupDbContext contexto) => _contexto = contexto;

    public async Task<PaginaAuditoria> Consultar(FiltroAuditoria filtro)
    {
        filtro.Validar();
        var consulta = Filtrar(filtro);
        var total = await consulta.CountAsync();
        var registros = await consulta.OrderByDescending(item => item.DataHoraUtc)
            .ThenByDescending(item => item.Id)
            .Skip((filtro.Pagina - 1) * filtro.TamanhoPagina)
            .Take(filtro.TamanhoPagina).ToListAsync();
        return new PaginaAuditoria(total, registros);
    }

    private IQueryable<RegistroAuditoria> Filtrar(FiltroAuditoria filtro)
    {
        var consulta = FiltrarDatas(_contexto.Auditoria.AsNoTracking(), filtro);
        if (filtro.ContatoId.HasValue)
            consulta = consulta.Where(item => item.ContatoId == filtro.ContatoId);
        if (!string.IsNullOrWhiteSpace(filtro.Usuario))
            consulta = consulta.Where(item => item.Usuario == filtro.Usuario);

        return consulta;
    }

    private static IQueryable<RegistroAuditoria> FiltrarDatas(
        IQueryable<RegistroAuditoria> consulta, FiltroAuditoria filtro)
    {
        if (filtro.DataInicio.HasValue)
            consulta = consulta.Where(item => item.DataHoraUtc >= filtro.DataInicio.Value.ToDateTime(TimeOnly.MinValue));
        if (filtro.DataFim.HasValue)
            consulta = consulta.Where(item => item.DataHoraUtc < filtro.DataFim.Value.AddDays(1).ToDateTime(TimeOnly.MinValue));

        return consulta;
    }
}

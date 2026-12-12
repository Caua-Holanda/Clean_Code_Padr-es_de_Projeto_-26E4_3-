using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MedGroup;
using MedGroup.Controllers;
using MedGroup.DomainModel.Entities;
using MedGroup.DomainService;

namespace Tests.MedGroup;

public sealed class ArquiteturaTests
{
    [Fact]
    public void ModeloEfMapeiaNomeEIdentidadeSemAcessarBanco()
    {
        var opcoes = new DbContextOptionsBuilder<MedGroupDbContext>()
            .UseSqlServer("Server=localhost;Database=SomenteModelo;Integrated Security=True").Options;
        using var contexto = new MedGroupDbContext(opcoes);
        var entidade = contexto.Model.FindEntityType(typeof(Contato))!;
        Assert.Equal("Contato", entidade.GetTableName());
        Assert.NotNull(entidade.FindNavigation(nameof(Contato.NomeCompleto)));
        Assert.Contains("SELECT", contexto.Contatos.ToQueryString());
    }

    [Fact]
    public void ComposicaoResolveControladoresEIntegracao()
    {
        var servicos = new ServiceCollection();
        servicos.AddDbContext<MedGroupDbContext>(opcoes => opcoes.UseSqlServer("Server=localhost"));
        servicos.AdicionarAplicacao();
        servicos.AdicionarCrm(new ConfigurationBuilder().Build());
        using var provedor = servicos.BuildServiceProvider();
        using var escopo = provedor.CreateScope();
        Assert.NotNull(ActivatorUtilities.CreateInstance<ContatoController>(escopo.ServiceProvider));
        Assert.NotNull(escopo.ServiceProvider.GetRequiredService<ExportacaoContatoService>());
    }

    [Fact]
    public void DominioEServicosNaoReferenciamInfraestruturaOuAspNet()
    {
        var referencias = typeof(Contato).Assembly.GetReferencedAssemblies()
            .Concat(typeof(ContatoService).Assembly.GetReferencedAssemblies());
        Assert.DoesNotContain(referencias, referencia =>
            referencia.Name!.Contains("Infra") || referencia.Name.Contains("AspNetCore")
            || referencia.Name.Contains("EntityFrameworkCore"));
    }
}

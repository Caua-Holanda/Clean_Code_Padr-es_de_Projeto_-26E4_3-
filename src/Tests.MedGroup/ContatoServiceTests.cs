using Microsoft.AspNetCore.Mvc;
using Moq;
using MedGroup.DomainModel.Interfaces.UoW;
using MedGroup.Controllers;
using MedGroup.DomainModel.Builders;
using MedGroup.DomainModel.Entities;
using MedGroup.DomainModel.Interfaces.Repositories;
using MedGroup.DomainService;

namespace Tests.MedGroup;

public sealed class ContatoServiceTests
{
    private readonly Mock<IContatoRepository> _repositorio = new();
    private readonly Mock<IUnitOfWork> _transacao = new();

    private ContatoService Servico() => new(_repositorio.Object, _transacao.Object);

    [Fact]
    public async Task CadastroPersisteEConfirma()
    {
        var contato = ContatoTests.Adulto();
        Assert.Same(contato, await Servico().AdicionarContato(contato));
        _repositorio.Verify(repo => repo.Create(contato), Times.Once);
        _transacao.Verify(transacao => transacao.CommitAsync(), Times.Once);
    }

    [Fact]
    public async Task ConsultaPorIdRetornaIdentidadeOriginal()
    {
        var contato = ContatoTests.Adulto();
        _repositorio.Setup(repo => repo.Read(contato.Id)).ReturnsAsync(contato);
        Assert.Equal(contato.Id, (await Servico().ListarContatoId(contato.Id))!.Id);
    }

    [Fact]
    public async Task ListagemExibeSomenteAtivos()
    {
        var ativo = ContatoTests.Adulto();
        var inativo = ContatoTests.Adulto();
        inativo.AlternarStatusAtivo();
        _repositorio.Setup(repo => repo.ReadAll()).ReturnsAsync(new[] { ativo, inativo });
        Assert.Same(ativo, Assert.Single(await Servico().ListarContatos()));
    }

    [Fact]
    public async Task EndpointAlternaUmaVezEPermiteReativar()
    {
        var contato = ContatoTests.Adulto();
        _repositorio.Setup(repo => repo.Read(contato.Id)).ReturnsAsync(contato);
        var controller = new ContatoController(Servico(), new ContatoBuilder());
        await controller.AlternarStatus(contato.Id);
        Assert.False(contato.Ativo);
        await controller.AlternarStatus(contato.Id);
        Assert.True(contato.Ativo);
        _transacao.Verify(transacao => transacao.CommitAsync(), Times.Exactly(2));
    }

    [Fact]
    public async Task ExclusaoAguardaRepositorioAntesDeConfirmar()
    {
        var exclusao = new TaskCompletionSource<bool>();
        var id = Guid.NewGuid();
        _repositorio.Setup(repo => repo.Delete(id)).Returns(exclusao.Task);
        var operacao = Servico().DeletarContato(id);
        _transacao.Verify(transacao => transacao.CommitAsync(), Times.Never);
        exclusao.SetResult(true);
        Assert.True(await operacao);
        _transacao.Verify(transacao => transacao.CommitAsync(), Times.Once);
    }

    [Fact]
    public async Task ExclusaoAusenteNaoConfirmaTransacao()
    {
        Assert.False(await Servico().DeletarContato(Guid.NewGuid()));
        _transacao.Verify(transacao => transacao.CommitAsync(), Times.Never);
    }

    [Fact]
    public async Task FalhaNaExclusaoNaoConfirmaTransacao()
    {
        _repositorio.Setup(repo => repo.Delete(It.IsAny<Guid>())).ThrowsAsync(new IOException());
        await Assert.ThrowsAsync<IOException>(() => Servico().DeletarContato(Guid.NewGuid()));
        _transacao.Verify(transacao => transacao.CommitAsync(), Times.Never);
    }

    [Fact]
    public async Task EndpointRetorna404ParaContatoAusente()
    {
        var controller = new ContatoController(Servico(), new ContatoBuilder());
        Assert.IsType<NotFoundResult>((await controller.Obter(Guid.NewGuid())).Result);
        Assert.IsType<NotFoundResult>(await controller.Excluir(Guid.NewGuid()));
    }
}

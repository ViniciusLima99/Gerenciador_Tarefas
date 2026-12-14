using gerenciadorTarefas.Controllers;
using gerenciadorTarefas.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace GerenciadorTarefas.Tests;

public class TaskControllerTests
{
    private static ApplicationDbContext NovoBanco()
    {
        var opcoes = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new ApplicationDbContext(opcoes);
    }

    private static TaskController NovoController(ApplicationDbContext db) =>
        new(db) { TempData = new TempDataDictionary(new DefaultHttpContext(), new TempDataProviderFalso()) };

    [Fact]
    public async Task CriarSalvaERedireciona()
    {
        using var db = NovoBanco();
        var resultado = await NovoController(db).Criar(new Tarefas { Titulo = "Pagar boleto", Prazo = DateTime.Today });

        Assert.IsType<RedirectToActionResult>(resultado);
        var salva = Assert.Single(db.Tarefas);
        Assert.Equal("Pagar boleto", salva.Titulo);
        Assert.False(salva.Concluida);
    }

    [Fact]
    public async Task CriarComModeloInvalidoVoltaParaOFormulario()
    {
        using var db = NovoBanco();
        var controller = NovoController(db);
        controller.ModelState.AddModelError("Titulo", "Informe o título.");

        var resultado = await controller.Criar(new Tarefas());

        Assert.IsType<ViewResult>(resultado);
        Assert.Empty(db.Tarefas);
    }

    [Fact]
    public async Task IndexFiltraPendentesPorPadraoEOrdenaPorPrazo()
    {
        using var db = NovoBanco();
        db.Tarefas.AddRange(
            new Tarefas { Titulo = "Sem prazo" },
            new Tarefas { Titulo = "Amanhã", Prazo = DateTime.Today.AddDays(1) },
            new Tarefas { Titulo = "Hoje", Prazo = DateTime.Today },
            new Tarefas { Titulo = "Feita", Concluida = true });
        await db.SaveChangesAsync();

        var view = Assert.IsType<ViewResult>(await NovoController(db).Index());
        var titulos = Assert.IsAssignableFrom<IEnumerable<Tarefas>>(view.Model).Select(t => t.Titulo);

        Assert.Equal(new[] { "Hoje", "Amanhã", "Sem prazo" }, titulos);
    }

    [Fact]
    public async Task IndexMostraConcluidas()
    {
        using var db = NovoBanco();
        db.Tarefas.AddRange(new Tarefas { Titulo = "A" }, new Tarefas { Titulo = "B", Concluida = true });
        await db.SaveChangesAsync();

        var view = Assert.IsType<ViewResult>(await NovoController(db).Index("concluidas"));
        Assert.Equal("B", Assert.Single(Assert.IsAssignableFrom<IEnumerable<Tarefas>>(view.Model)).Titulo);
    }

    [Fact]
    public async Task ConcluirAlternaOStatus()
    {
        using var db = NovoBanco();
        var tarefa = new Tarefas { Titulo = "Estudar" };
        db.Tarefas.Add(tarefa);
        await db.SaveChangesAsync();
        var controller = NovoController(db);

        await controller.Concluir(tarefa.Id);
        Assert.True(db.Tarefas.Single().Concluida);

        await controller.Concluir(tarefa.Id);
        Assert.False(db.Tarefas.Single().Concluida);
    }

    [Fact]
    public async Task EditarNaoAlteraDataDeCriacao()
    {
        using var db = NovoBanco();
        var criada = new DateTime(2025, 1, 10);
        var tarefa = new Tarefas { Titulo = "Antigo", CriadaEm = criada };
        db.Tarefas.Add(tarefa);
        await db.SaveChangesAsync();

        await NovoController(db).Editar(tarefa.Id, new Tarefas { Titulo = "Novo", CriadaEm = DateTime.Now });

        var salva = db.Tarefas.Single();
        Assert.Equal("Novo", salva.Titulo);
        Assert.Equal(criada, salva.CriadaEm);
    }

    [Fact]
    public async Task EditarOuExcluirInexistenteDevolveNotFound()
    {
        using var db = NovoBanco();
        var controller = NovoController(db);

        Assert.IsType<NotFoundResult>(await controller.Editar(99));
        Assert.IsType<NotFoundResult>(await controller.ExcluirConfirmacao(99));
    }

    [Fact]
    public async Task ExcluirRemove()
    {
        using var db = NovoBanco();
        var tarefa = new Tarefas { Titulo = "Apagar" };
        db.Tarefas.Add(tarefa);
        await db.SaveChangesAsync();

        await NovoController(db).ExcluirConfirmacao(tarefa.Id);

        Assert.Empty(db.Tarefas);
    }

    [Fact]
    public void AtrasadaSoParaPendenteComPrazoVencido()
    {
        var hoje = new DateTime(2026, 6, 10);
        Assert.True(new Tarefas { Prazo = hoje.AddDays(-1) }.Atrasada(hoje));
        Assert.False(new Tarefas { Prazo = hoje }.Atrasada(hoje));
        Assert.False(new Tarefas { Prazo = hoje.AddDays(-1), Concluida = true }.Atrasada(hoje));
        Assert.False(new Tarefas().Atrasada(hoje));
    }

    private sealed class TempDataProviderFalso : ITempDataProvider
    {
        public IDictionary<string, object> LoadTempData(HttpContext context) => new Dictionary<string, object>();
        public void SaveTempData(HttpContext context, IDictionary<string, object> values) { }
    }
}

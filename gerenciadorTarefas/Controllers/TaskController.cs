using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using gerenciadorTarefas.Models;

namespace gerenciadorTarefas.Controllers
{
    [Route("Task")]
    public class TaskController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TaskController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("")]
        public async Task<IActionResult> Index(string filtro = "pendentes")
        {
            IQueryable<Tarefas> consulta = _context.Tarefas;
            consulta = filtro switch
            {
                "concluidas" => consulta.Where(t => t.Concluida),
                "todas" => consulta,
                _ => consulta.Where(t => !t.Concluida),
            };

            ViewBag.Filtro = filtro is "concluidas" or "todas" ? filtro : "pendentes";
            var tarefas = await consulta
                .OrderBy(t => t.Concluida)
                .ThenBy(t => t.Prazo == null)
                .ThenBy(t => t.Prazo)
                .ThenByDescending(t => t.CriadaEm)
                .ToListAsync();
            return View(tarefas);
        }

        [HttpGet("Criar")]
        public IActionResult Criar() => View(new Tarefas());

        [HttpPost("Criar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Criar([Bind("Titulo,Descricao,Prazo")] Tarefas tarefa)
        {
            if (!ModelState.IsValid) return View(tarefa);

            tarefa.CriadaEm = DateTime.Now;
            _context.Tarefas.Add(tarefa);
            await _context.SaveChangesAsync();
            TempData["Mensagem"] = "Tarefa criada.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet("Editar/{id:int}")]
        public async Task<IActionResult> Editar(int id)
        {
            var tarefa = await _context.Tarefas.FindAsync(id);
            return tarefa == null ? NotFound() : View(tarefa);
        }

        [HttpPost("Editar/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, [Bind("Titulo,Descricao,Prazo,Concluida")] Tarefas dados)
        {
            var tarefa = await _context.Tarefas.FindAsync(id);
            if (tarefa == null) return NotFound();

            if (!ModelState.IsValid)
            {
                dados.Id = id;
                return View(dados);
            }

            tarefa.Titulo = dados.Titulo;
            tarefa.Descricao = dados.Descricao;
            tarefa.Prazo = dados.Prazo;
            tarefa.Concluida = dados.Concluida;
            await _context.SaveChangesAsync();
            TempData["Mensagem"] = "Tarefa atualizada.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost("Concluir/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Concluir(int id, string filtro = "pendentes")
        {
            var tarefa = await _context.Tarefas.FindAsync(id);
            if (tarefa == null) return NotFound();

            tarefa.Concluida = !tarefa.Concluida;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index), new { filtro });
        }

        [HttpGet("Excluir/{id:int}")]
        public async Task<IActionResult> Excluir(int id)
        {
            var tarefa = await _context.Tarefas.FindAsync(id);
            return tarefa == null ? NotFound() : View(tarefa);
        }

        [HttpPost("Excluir/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ExcluirConfirmacao(int id)
        {
            var tarefa = await _context.Tarefas.FindAsync(id);
            if (tarefa == null) return NotFound();

            _context.Tarefas.Remove(tarefa);
            await _context.SaveChangesAsync();
            TempData["Mensagem"] = "Tarefa excluída.";
            return RedirectToAction(nameof(Index));
        }
    }
}

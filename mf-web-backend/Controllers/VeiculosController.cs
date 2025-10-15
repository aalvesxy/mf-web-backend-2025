using mf_web_backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace mf_web_backend.Controllers
{
    public class VeiculosController : Controller
    {
        private readonly AppDbContext _context;

        public VeiculosController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var dados = await _context.Veiculos.ToListAsync();

            return View(dados);
        }

        // Exibe o formulário para adicionar um novo veículo.
        public IActionResult Create()
        {
            return View();
        }

        // Adiciona um novo veículo no Banco de Dados.
        [HttpPost]
        public async Task<IActionResult> Create(Veiculo veiculo)
        {
            if (ModelState.IsValid) // Verifica se os dados são válidos (no caso, os Required(ErrorMessage="Campo obrigatório!"))
            {
                _context.Veiculos.Add(veiculo);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }

            return View(veiculo);
        }

        // Vai receber os dados para editar.
        public async Task<IActionResult> Edit(int? id) // ID da rota do veículo (Quando você coloca ? em tipo de dado quer dizer que ele pode ser NULL)
        {
            // Se você colocar o edit e o id estiver em branco, tem que retornar a página NotFound.

            if (id == null)
            {
                return NotFound(); // Página com o erro 404 (Recurso não encontrado.)
            }

            // Ele pega os dados e retorna para o formulário
            var dados = await _context.Veiculos.FindAsync(id); // Vai fazer uma consulta para localizar o Veículo com aquele determinado ID.

            if (dados == null) // Se ele não encontrar os dados vai retornar a página com o erro 404
            {
                return NotFound();
            }

            return View(dados);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, Veiculo veiculo)
        {
            if (id != veiculo.Id) // Ao receber a rota, eu vou ter o Id da rota e os dados do veículo. de ser alterado. Então eu não posso permitir que esses dados sejam diferentes.
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                _context.Veiculos.Update(veiculo);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }

            return View();
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var dados = await _context.Veiculos.FindAsync(id);

            if (dados == null)
            {
                return NotFound();
            }

            return View(dados);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var dados = await _context.Veiculos.FindAsync(id);

            if (dados == null)
            {
                return NotFound();
            }

            return View(dados);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var dados = await _context.Veiculos.FindAsync(id);

            if (dados == null)
            {
                return NotFound();
            }

            _context.Veiculos.Remove(dados);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }
    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TechSolutionsTI.Data;
using TechSolutionsTI.Models;

namespace TechSolutionsTI.Controllers
{
    [Authorize]
    public class CategoriasServicioController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CategoriasServicioController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: CategoriasServicio
        public async Task<IActionResult> Index()
        {
            var lista = _context.CategoriasServicio.Include(c => c.Usuario);
            return View(await lista.ToListAsync());
        }

        // GET: CategoriasServicio/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var categoria = await _context.CategoriasServicio
                .Include(c => c.Usuario)
                .FirstOrDefaultAsync(m => m.CategoriaId == id);
            if (categoria == null) return NotFound();

            return View(categoria);
        }

        // GET: CategoriasServicio/Create
        public IActionResult Create()
        {
            ViewData["UsuarioRegistro"] = new SelectList(_context.Usuarios, "UsuarioId", "NombreUsuario");
            return View();
        }

        // POST: CategoriasServicio/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CategoriaId,NombreCategoria,Descripcion,PrioridadDefault,TiempoRespuestaHoras,Estado,UsuarioRegistro")] CategoriaServicio categoriaServicio)
        {
            if (ModelState.IsValid)
            {
                categoriaServicio.FechaCreacion = DateTime.Now;
                _context.Add(categoriaServicio);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["UsuarioRegistro"] = new SelectList(_context.Usuarios, "UsuarioId", "NombreUsuario", categoriaServicio.UsuarioRegistro);
            return View(categoriaServicio);
        }

        // GET: CategoriasServicio/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var categoriaServicio = await _context.CategoriasServicio.FindAsync(id);
            if (categoriaServicio == null) return NotFound();

            ViewData["UsuarioRegistro"] = new SelectList(_context.Usuarios, "UsuarioId", "NombreUsuario", categoriaServicio.UsuarioRegistro);
            return View(categoriaServicio);
        }

        // POST: CategoriasServicio/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("CategoriaId,NombreCategoria,Descripcion,PrioridadDefault,TiempoRespuestaHoras,Estado,FechaCreacion,UsuarioRegistro")] CategoriaServicio categoriaServicio)
        {
            if (id != categoriaServicio.CategoriaId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(categoriaServicio);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CategoriaServicioExists(categoriaServicio.CategoriaId)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["UsuarioRegistro"] = new SelectList(_context.Usuarios, "UsuarioId", "NombreUsuario", categoriaServicio.UsuarioRegistro);
            return View(categoriaServicio);
        }

        // GET: CategoriasServicio/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var categoriaServicio = await _context.CategoriasServicio
                .Include(c => c.Usuario)
                .FirstOrDefaultAsync(m => m.CategoriaId == id);
            if (categoriaServicio == null) return NotFound();

            return View(categoriaServicio);
        }

        // POST: CategoriasServicio/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var categoriaServicio = await _context.CategoriasServicio.FindAsync(id);
            if (categoriaServicio != null) _context.CategoriasServicio.Remove(categoriaServicio);

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CategoriaServicioExists(int id)
        {
            return _context.CategoriasServicio.Any(e => e.CategoriaId == id);
        }
    }
}

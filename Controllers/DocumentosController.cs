using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TechSolutionsTI.Data;
using TechSolutionsTI.Models;

namespace TechSolutionsTI.Controllers
{
    [Authorize]
    public class DocumentosController : Controller
    {
        private readonly ApplicationDbContext _context;
        public DocumentosController(ApplicationDbContext context) { _context = context; }

        public async Task<IActionResult> Index()
        {
            var lista = _context.Documentos.Include(d => d.Cliente).Include(d => d.Usuario);
            return View(await lista.OrderByDescending(d => d.FechaSubida).ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var documento = await _context.Documentos.Include(d => d.Cliente).Include(d => d.Usuario).FirstOrDefaultAsync(m => m.DocumentoId == id);
            if (documento == null) return NotFound();
            return View(documento);
        }

        public IActionResult Create()
        {
            ViewData["ClienteId"] = new SelectList(_context.Clientes, "ClienteId", "NombreCliente");
            ViewData["UsuarioId"] = new SelectList(_context.Usuarios, "UsuarioId", "NombreUsuario");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("DocumentoId,ClienteId,NombreDocumento,TipoDocumento,RutaArchivo,UsuarioId,VersionDocumento,Estado")] Documento documento)
        {
            if (ModelState.IsValid)
            {
                documento.FechaSubida = DateTime.Now;
                _context.Add(documento);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ClienteId"] = new SelectList(_context.Clientes, "ClienteId", "NombreCliente", documento.ClienteId);
            ViewData["UsuarioId"] = new SelectList(_context.Usuarios, "UsuarioId", "NombreUsuario", documento.UsuarioId);
            return View(documento);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var documento = await _context.Documentos.FindAsync(id);
            if (documento == null) return NotFound();
            ViewData["ClienteId"] = new SelectList(_context.Clientes, "ClienteId", "NombreCliente", documento.ClienteId);
            ViewData["UsuarioId"] = new SelectList(_context.Usuarios, "UsuarioId", "NombreUsuario", documento.UsuarioId);
            return View(documento);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("DocumentoId,ClienteId,NombreDocumento,TipoDocumento,RutaArchivo,FechaSubida,UsuarioId,VersionDocumento,Estado")] Documento documento)
        {
            if (id != documento.DocumentoId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(documento);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DocumentoExists(documento.DocumentoId)) return NotFound();
                    else throw;
                }
            }
            ViewData["ClienteId"] = new SelectList(_context.Clientes, "ClienteId", "NombreCliente", documento.ClienteId);
            ViewData["UsuarioId"] = new SelectList(_context.Usuarios, "UsuarioId", "NombreUsuario", documento.UsuarioId);
            return View(documento);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var documento = await _context.Documentos.Include(d => d.Cliente).Include(d => d.Usuario).FirstOrDefaultAsync(m => m.DocumentoId == id);
            if (documento == null) return NotFound();
            return View(documento);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var documento = await _context.Documentos.FindAsync(id);
            if (documento != null) _context.Documentos.Remove(documento);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool DocumentoExists(int id) => _context.Documentos.Any(e => e.DocumentoId == id);
    }
}

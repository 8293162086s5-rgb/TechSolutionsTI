using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechSolutionsTI.Data;
using TechSolutionsTI.Models;

namespace TechSolutionsTI.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class EmpresaSoporteController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EmpresaSoporteController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.EmpresasSoporte.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var empresa = await _context.EmpresasSoporte.FirstOrDefaultAsync(m => m.EmpresaId == id);
            if (empresa == null) return NotFound();
            return View(empresa);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("EmpresaId,NombreEmpresa,Rnc,Direccion,Telefono,Correo,SitioWeb,Logo")] EmpresaSoporte empresa)
        {
            if (ModelState.IsValid)
            {
                empresa.FechaRegistro = DateTime.Now;
                try
                {
                    _context.Add(empresa);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException)
                {
                    ModelState.AddModelError(string.Empty, "Ocurrió un error al guardar. Verifique los datos ingresados.");
                }
            }
            return View(empresa);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var empresa = await _context.EmpresasSoporte.FindAsync(id);
            if (empresa == null) return NotFound();
            return View(empresa);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("EmpresaId,NombreEmpresa,Rnc,Direccion,Telefono,Correo,SitioWeb,Logo,FechaRegistro")] EmpresaSoporte empresa)
        {
            if (id != empresa.EmpresaId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(empresa);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EmpresaExists(empresa.EmpresaId)) return NotFound();
                    else throw;
                }
            }
            return View(empresa);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var empresa = await _context.EmpresasSoporte.FirstOrDefaultAsync(m => m.EmpresaId == id);
            if (empresa == null) return NotFound();
            return View(empresa);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var empresa = await _context.EmpresasSoporte.FindAsync(id);
            if (empresa != null) _context.EmpresasSoporte.Remove(empresa);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool EmpresaExists(int id) => _context.EmpresasSoporte.Any(e => e.EmpresaId == id);
    }
}

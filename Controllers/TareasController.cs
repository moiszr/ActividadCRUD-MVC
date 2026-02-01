using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ActividadCRUD.Data;
using ActividadCRUD.Models;

namespace ActividadCRUD.Controllers
{
    public class TareasController : Controller
    {
        private readonly AppDbContext _context;

        public TareasController(AppDbContext context)
        {
            _context = context;
        }

        // 1. LISTAR (Read)
        public async Task<IActionResult> Index()
        {
            return View(await _context.Tareas.ToListAsync());
        }

        // 2. CREAR (Vista)
        public IActionResult Create()
        {
            return View();
        }

        // 3. CREAR (Lógica)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Tarea tarea)
        {
            if (ModelState.IsValid)
            {
                _context.Add(tarea);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(tarea);
        }

        // 4. EDITAR (Vista)
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var tarea = await _context.Tareas.FindAsync(id);
            if (tarea == null) return NotFound();
            return View(tarea);
        }

        // 5. EDITAR (Lógica)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Tarea tarea)
        {
            if (id != tarea.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(tarea);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(tarea);
        }

        // 6. ELIMINAR (Lógica directa)
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var tarea = await _context.Tareas.FindAsync(id);
            if (tarea != null)
            {
                _context.Tareas.Remove(tarea);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
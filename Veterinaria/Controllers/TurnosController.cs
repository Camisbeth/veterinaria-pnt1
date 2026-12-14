using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Veterinaria.Data;
using Veterinaria.Models;

namespace Veterinaria.Controllers
{
    [Authorize]
    public class TurnosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TurnosController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Turnos
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Turnos.Include(t => t.Mascota).Include(t => t.Veterinario);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Turnos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var turno = await _context.Turnos
                .Include(t => t.Mascota)
                .Include(t => t.Veterinario)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (turno == null)
            {
                return NotFound();
            }

            return View(turno);
        }

        // GET: Turnos/Create
        public IActionResult Create()
        {
            ViewData["MascotaId"] = new SelectList(_context.Mascotas, "Id", "Nombre");
            ViewData["VeterinarioId"] = new SelectList(_context.Veterinarios, "Id", "NombreCompleto");
            return View();
        }

        // POST: Turnos/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,FechaHora,Motivo,MascotaId,VeterinarioId")] Turno turno)
        {
            if (turno.FechaHora < DateTime.Now)
            {
                ModelState.AddModelError("FechaHora", "La fecha y hora del turno no puede ser anterior a la fecha y hora actual.");
            }

            bool vetYaTieneTurnoEnEsaHora = await _context.Turnos.AnyAsync(t => t.VeterinarioId == turno.VeterinarioId && t.FechaHora == turno.FechaHora);

            if (vetYaTieneTurnoEnEsaHora)
            {
                ModelState.AddModelError("VeterinarioId", "El veterinario ya tiene un turno en esa fecha y hora.");
            }

            if (ModelState.IsValid)
            {
                _context.Add(turno);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["MascotaId"] = new SelectList(_context.Mascotas, "Id", "Nombre", turno.MascotaId);
            ViewData["VeterinarioId"] = new SelectList(_context.Veterinarios, "Id", "NombreCompleto", turno.VeterinarioId);
            return View(turno);
        }

        // GET: Turnos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var turno = await _context.Turnos.FindAsync(id);
            if (turno == null)
            {
                return NotFound();
            }
            ViewData["MascotaId"] = new SelectList(_context.Mascotas, "Id", "Nombre", turno.MascotaId);
            ViewData["VeterinarioId"] = new SelectList(_context.Veterinarios, "Id", "NombreCompleto", turno.VeterinarioId);
            return View(turno);
        }

        // POST: Turnos/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,FechaHora,Motivo,MascotaId,VeterinarioId")] Turno turno)
        {
            if (id != turno.Id)
            {
                return NotFound();
            }

            if (turno.FechaHora < DateTime.Now)
            {
                ModelState.AddModelError("FechaHora", "La fecha y hora del turno no puede ser anterior a la fecha y hora actual.");
            }

            bool vetYaTieneTurnoEnEsaHora = await _context.Turnos.AnyAsync(t => t.VeterinarioId == turno.VeterinarioId && t.FechaHora == turno.FechaHora && t.Id != turno.Id);

            if (vetYaTieneTurnoEnEsaHora)
            {
                ModelState.AddModelError("VeterinarioId", "El veterinario ya tiene un turno en esa fecha y hora.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(turno);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TurnoExists(turno.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["MascotaId"] = new SelectList(_context.Mascotas, "Id", "Nombre", turno.MascotaId);
            ViewData["VeterinarioId"] = new SelectList(_context.Veterinarios, "Id", "NombreCompleto", turno.VeterinarioId);
            return View(turno);
        }

        // GET: Turnos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var turno = await _context.Turnos
                .Include(t => t.Mascota)
                .Include(t => t.Veterinario)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (turno == null)
            {
                return NotFound();
            }

            return View(turno);
        }

        // POST: Turnos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var turno = await _context.Turnos.FindAsync(id);
            if (turno != null)
            {
                _context.Turnos.Remove(turno);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TurnoExists(int id)
        {
            return _context.Turnos.Any(e => e.Id == id);
        }
    }
}

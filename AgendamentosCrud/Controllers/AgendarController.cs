using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AgendamentosCrud.Areas.Identity.Data;
using Microsoft.AspNetCore.Authorization;

namespace AgendamentosCrud.Controllers
{
    [Authorize]
    public class AgendarController : Controller
    {
        private readonly AgendamentosCrudContext _context;

        public AgendarController(AgendamentosCrudContext context)
        {
            _context = context;
        }

        // GET: Agendar
        public async Task<IActionResult> Index()
        {
            return View(await _context.Agendamentos.ToListAsync());
        }

        // GET: Agendar/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var agendar = await _context.Agendamentos
                .FirstOrDefaultAsync(m => m.IdAgendar == id);
            if (agendar == null)
            {
                return NotFound();
            }

            return View(agendar);
        }

        // GET: Agendar/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Agendar/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdAgendar,Servico,Data")] Agendar agendar)
        {
            if (ModelState.IsValid)
            {
                _context.Add(agendar);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(agendar);
        }

        // GET: Agendar/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var agendar = await _context.Agendamentos.FindAsync(id);
            if (agendar == null)
            {
                return NotFound();
            }
            return View(agendar);
        }

        // POST: Agendar/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdAgendar,Servico,Data")] Agendar agendar)
        {
            if (id != agendar.IdAgendar)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(agendar);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AgendarExists(agendar.IdAgendar))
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
            return View(agendar);
        }

        // GET: Agendar/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var agendar = await _context.Agendamentos
                .FirstOrDefaultAsync(m => m.IdAgendar == id);
            if (agendar == null)
            {
                return NotFound();
            }

            return View(agendar);
        }

        // POST: Agendar/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var agendar = await _context.Agendamentos.FindAsync(id);
            if (agendar != null)
            {
                _context.Agendamentos.Remove(agendar);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool AgendarExists(int id)
        {
            return _context.Agendamentos.Any(e => e.IdAgendar == id);
        }
    }
}

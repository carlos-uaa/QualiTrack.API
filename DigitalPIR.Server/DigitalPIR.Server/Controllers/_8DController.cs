using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using DigitalPIR.Server;
using DigitalPIR.Server.Models.PIR_Models;
using Microsoft.AspNetCore.Cors;

namespace DigitalPIR.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class _8DController : Controller
    {
        private readonly DatabaseContext _context;

        public _8DController(DatabaseContext context)
        {
            _context = context;
        }

        // GET: _8D
        [HttpGet]
        public async Task<IActionResult> Index()
        {
              return _context._8Ds != null ? 
                          View(await _context._8Ds.ToListAsync()) :
                          Problem("Entity set 'DatabaseContext._8Ds'  is null.");
        }

        // GET: _8D/Details/5
        [HttpGet("{id}", Name = "get8D")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context._8Ds == null)
            {
                return NotFound();
            }

            var _8D = await _context._8Ds
                .FirstOrDefaultAsync(m => m.ID == id);
            if (_8D == null)
            {
                return NotFound();
            }

            return View(_8D);
        }

        // GET: _8D/Create
        //public IActionResult Create()
        //{
        //    return View();
        //}

        // POST: _8D/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ID,status")] _8D _8D)
        {
            if (ModelState.IsValid)
            {
                _context.Add(_8D);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(_8D);
        }

        // GET: _8D/Edit/5
        //public async Task<IActionResult> Edit(int? id)
        //{
        //    if (id == null || _context._8Ds == null)
        //    {
        //        return NotFound();
        //    }

        //    var _8D = await _context._8Ds.FindAsync(id);
        //    if (_8D == null)
        //    {
        //        return NotFound();
        //    }
        //    return View(_8D);
        //}

        // POST: _8D/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPut]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ID,status")] _8D _8D)
        {
            if (id != _8D.ID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(_8D);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_8DExists(_8D.ID))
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
            return View(_8D);
        }

        // GET: _8D/Delete/5
        //public async Task<IActionResult> Delete(int? id)
        //{
        //    if (id == null || _context._8Ds == null)
        //    {
        //        return NotFound();
        //    }

        //    var _8D = await _context._8Ds
        //        .FirstOrDefaultAsync(m => m.ID == id);
        //    if (_8D == null)
        //    {
        //        return NotFound();
        //    }

        //    return View(_8D);
        //}

        // POST: _8D/Delete/5
        [HttpDelete("Remove/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context._8Ds == null)
            {
                return Problem("Entity set 'DatabaseContext._8Ds'  is null.");
            }
            var _8D = await _context._8Ds.FindAsync(id);
            if (_8D != null)
            {
                _context._8Ds.Remove(_8D);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool _8DExists(int id)
        {
          return (_context._8Ds?.Any(e => e.ID == id)).GetValueOrDefault();
        }
    }
}

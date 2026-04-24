using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using PortalAcademico.Data;
using PortalAcademico.Models;

namespace PortalAcademico.Controllers;

[Authorize(Roles = "Coordinador")]
public class CoordinadorController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IDistributedCache _cache;

    public CoordinadorController(ApplicationDbContext context, IDistributedCache cache)
    {
        _context = context;
        _cache = cache;
    }

    
    public async Task<IActionResult> Index()
    {
        var cursos = await _context.Cursos.ToListAsync();
        return View(cursos);
    }

    
    public IActionResult Create()
    {
        return View();
    }

    
    [HttpPost]
    public async Task<IActionResult> Create(Curso c)
    {
        if (!ModelState.IsValid)
            return View(c);

        
        if (await _context.Cursos.AnyAsync(x => x.Codigo == c.Codigo))
        {
            ModelState.AddModelError("Codigo", "El código ya existe");
            return View(c);
        }

        
        if (c.HorarioInicio >= c.HorarioFin)
        {
            ModelState.AddModelError("", "El horario de inicio debe ser menor al de fin");
            return View(c);
        }

        c.Activo = true;

        _context.Cursos.Add(c);
        await _context.SaveChangesAsync();

        
        try
        {
            await _cache.RemoveAsync("cursos_activos");
        }
        catch { }

        return RedirectToAction("Index");
    }

    
    public async Task<IActionResult> Edit(int id)
    {
        var curso = await _context.Cursos.FindAsync(id);
        if (curso == null) return NotFound();

        return View(curso);
    }

    
    [HttpPost]
    public async Task<IActionResult> Edit(Curso c)
    {
        if (!ModelState.IsValid)
            return View(c);

        // 🔥 VALIDAR CÓDIGO ÚNICO (excluyendo el mismo curso)
        if (await _context.Cursos.AnyAsync(x => x.Codigo == c.Codigo && x.Id != c.Id))
        {
            ModelState.AddModelError("Codigo", "El código ya existe");
            return View(c);
        }

        
        if (c.HorarioInicio >= c.HorarioFin)
        {
            ModelState.AddModelError("", "El horario de inicio debe ser menor al de fin");
            return View(c);
        }

        _context.Cursos.Update(c);
        await _context.SaveChangesAsync();

        
        try
        {
            await _cache.RemoveAsync("cursos_activos");
        }
        catch { }

        return RedirectToAction("Index");
    }

    
    public async Task<IActionResult> Delete(int id)
    {
        var curso = await _context.Cursos.FindAsync(id);
        if (curso == null) return NotFound();

        curso.Activo = false;

        _context.Cursos.Update(curso);
        await _context.SaveChangesAsync();

        
        try
        {
            await _cache.RemoveAsync("cursos_activos");
        }
        catch { }

        return RedirectToAction("Index");
    }
}
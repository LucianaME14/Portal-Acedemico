using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using PortalAcademico.Data;
using PortalAcademico.Models;
using System.Text.Json;

namespace PortalAcademico.Controllers;

public class CursosController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IDistributedCache _cache;

    public CursosController(ApplicationDbContext context, IDistributedCache cache)
    {
        _context = context;
        _cache = cache;
    }

    
    public async Task<IActionResult> Index(string nombre)
    {
        string cacheCursos = null;
        List<Curso> cursos;

        
        try
        {
            cacheCursos = await _cache.GetStringAsync("cursos_activos");
        }
        catch
        {
            
        }

        if (string.IsNullOrEmpty(cacheCursos))
        {
            
            cursos = await _context.Cursos
                .Where(c => c.Activo)
                .ToListAsync();

            
            try
            {
                var opciones = new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(60)
                };

                await _cache.SetStringAsync(
                    "cursos_activos",
                    JsonSerializer.Serialize(cursos),
                    opciones
                );
            }
            catch
            {
                
            }
        }
        else
        {
            
            cursos = JsonSerializer.Deserialize<List<Curso>>(cacheCursos) ?? new List<Curso>();
        }

       
        if (!string.IsNullOrEmpty(nombre))
        {
            cursos = cursos
                .Where(c => c.Nombre.Contains(nombre, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        return View(cursos);
    }

    
    public async Task<IActionResult> Details(int id)
    {
        var curso = await _context.Cursos
            .FirstOrDefaultAsync(c => c.Id == id && c.Activo);

        if (curso == null)
            return NotFound();

        
        HttpContext.Session.SetString("ultimoCurso", curso.Nombre);
        HttpContext.Session.SetString("ultimoCursoId", curso.Id.ToString());

        return View(curso);
    }
}
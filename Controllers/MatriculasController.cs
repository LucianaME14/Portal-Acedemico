using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortalAcademico.Data;
using PortalAcademico.Models;
using System.Security.Claims;

public class MatriculasController : Controller
{
    private readonly ApplicationDbContext _context;

    public MatriculasController(ApplicationDbContext context)
    {
        _context = context;
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Inscribirse(int cursoId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var curso = await _context.Cursos.Include(c => c.Matriculas)
            .FirstOrDefaultAsync(c => c.Id == cursoId);

        if (curso.Matriculas.Count >= curso.CupoMaximo)
        {
            TempData["Error"] = "Cupo lleno";
            return RedirectToAction("Details", "Cursos", new { id = cursoId });
        }

        var existe = _context.Matriculas.Any(m => m.CursoId == cursoId && m.UsuarioId == userId);
        if (existe)
        {
            TempData["Error"] = "Ya inscrito";
            return RedirectToAction("Details", "Cursos", new { id = cursoId });
        }

        _context.Add(new Matricula { CursoId = cursoId, UsuarioId = userId });
        await _context.SaveChangesAsync();

        TempData["Ok"] = "Inscripción exitosa";
        return RedirectToAction("Details", "Cursos", new { id = cursoId });
    }
}
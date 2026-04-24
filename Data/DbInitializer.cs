using Microsoft.AspNetCore.Identity;
using PortalAcademico.Models;

namespace PortalAcademico.Data;

public static class DbInitializer
{
    public static async Task Seed(IServiceProvider services)
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

        context.Database.EnsureCreated();

        
        if (!await roleManager.RoleExistsAsync("Coordinador"))
            await roleManager.CreateAsync(new IdentityRole("Coordinador"));

        
        var user = await userManager.FindByEmailAsync("admin@uni.com");

        
        if (user == null)
        {
            user = new ApplicationUser
            {
                UserName = "admin@uni.com",
                Email = "admin@uni.com"
            };

            await userManager.CreateAsync(user, "Admin123!");
        }

        
        if (!await userManager.IsInRoleAsync(user, "Coordinador"))
        {
            await userManager.AddToRoleAsync(user, "Coordinador");
        }

        
        if (!context.Cursos.Any())
        {
            context.Cursos.AddRange(
                new Curso { Codigo="C1", Nombre="Matematica Discreta", Creditos=3, CupoMaximo=2, HorarioInicio=DateTime.Today.AddHours(8), HorarioFin=DateTime.Today.AddHours(10), Activo = true },
                new Curso { Codigo="C2", Nombre="Programacion", Creditos=4, CupoMaximo=2, HorarioInicio=DateTime.Today.AddHours(10), HorarioFin=DateTime.Today.AddHours(12), Activo = true },
                new Curso { Codigo="C3", Nombre="Base de Datos", Creditos=3, CupoMaximo=2, HorarioInicio=DateTime.Today.AddHours(12), HorarioFin=DateTime.Today.AddHours(14), Activo = true }
            );

            await context.SaveChangesAsync();
        }
    }
}
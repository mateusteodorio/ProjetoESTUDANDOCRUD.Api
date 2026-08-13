using ESTUDANDOCRUD.Api.Controllers.Models;
using Microsoft.EntityFrameworkCore;

namespace ESTUDANDOCRUD.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext
            (DbContextOptions<AppDbContext>options) : base(options)
        {

        }

        public DbSet<Departamento> Departamentos { get; set; }
        public DbSet<Funcionario> Funcionarios { get; set; } 
    }
}

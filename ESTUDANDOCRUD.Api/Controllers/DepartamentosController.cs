using ESTUDANDOCRUD.Api.Controllers.Models;
using ESTUDANDOCRUD.Api.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ESTUDANDOCRUD.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartamentosController : ControllerBase
    {
        private readonly AppDbContext _context;
        public DepartamentosController(AppDbContext context) 
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Departamento>>>
            GetDepartamentos()
        {
            return await _context.Departamentos.ToListAsync();
        }

        [HttpPost]
        public async Task<IActionResult> PostDepartamento(Departamento departamento)
        {
            _context.Departamentos.Add(departamento);
            await _context.SaveChangesAsync();

            return Ok("Departamento criado com sucesso");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> AlterarDepartamento(int id, Departamento departamento)
        {
            if (id != departamento.ID)
            {
                return BadRequest();
            }

            _context.Entry(departamento).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]

        public async Task<IActionResult>
            DeleteDepartamento(int id)
        {
            var departamento = await _context.Departamentos.FindAsync(id);

            if (departamento == null)
            {
                return NotFound();
            }

            _context.Departamentos.Remove(departamento);
            await _context.SaveChangesAsync();

            return NoContent();
        }

    }
}

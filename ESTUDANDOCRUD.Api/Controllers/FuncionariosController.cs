using ESTUDANDOCRUD.Api.Controllers.Models;
using ESTUDANDOCRUD.Api.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ESTUDANDOCRUD.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FuncionariosController : ControllerBase
    {
        private readonly AppDbContext _context;
        public FuncionariosController(AppDbContext context)
        {
            _context = context;
        }



        [HttpGet]
        public async Task<ActionResult<IEnumerable<Funcionario>>>
            GetFuncionarios()
        {
            return await _context.Funcionarios.ToListAsync();
        }

        [HttpPost]
        public async Task<IActionResult> PostFuncionario(Funcionario funcionario)
        {

            var departamentoExiste = await
                _context.Departamentos.AnyAsync(d => d.ID == funcionario.DepartamentoId);
            _context.Funcionarios.Add(funcionario);

            if (!departamentoExiste) 
            {
                return BadRequest("Departamento não existe");
            
            }
            await _context.SaveChangesAsync();

            return Ok("Funcionario cadastrado com sucesso");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> AlterarFuncionario(int id, Funcionario funcionario)
        {
            if (id != funcionario.Id) {
                return BadRequest();
            }

            _context.Entry(funcionario).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]

        public async Task<IActionResult>
            DeleteFuncionario(int id)
        {
            var funcionario = await _context.Funcionarios.FindAsync(id);

            if (funcionario == null)
            {
                return NotFound();
            }

            _context.Funcionarios.Remove(funcionario);
            await _context.SaveChangesAsync();

            return NoContent();
        }


    }
}



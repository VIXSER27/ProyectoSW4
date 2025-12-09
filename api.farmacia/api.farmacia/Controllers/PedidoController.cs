using ApiLogin.Contexts;
using ApiLogin.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApiLogin.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PedidosController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public PedidosController(ApplicationDbContext context)
        {
            _context = context;
        }

       
        [HttpGet]
        public async Task<ActionResult<List<Pedido>>> GetPedidos()
        {
            return await _context.Pedidos.ToListAsync();
        }

        [HttpGet("{id_pedido}")]
        public async Task<ActionResult<Pedido>> GetPedido(int id_pedido)
        {
            var pedido = await _context.Pedidos.FindAsync(id_pedido);

            if (pedido == null)
                return NotFound();

            return Ok(pedido);
        }

       
        [HttpPost]
        public async Task<ActionResult> CrearPedido([FromBody] Pedido pedido)
        {
            if (pedido == null || !ModelState.IsValid)
                return BadRequest(ModelState);

            _context.Pedidos.Add(pedido);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetPedido), new { id_pedido = pedido.id_pedido }, pedido);
        }

       
        [HttpDelete("{id_pedido}")]
        public async Task<ActionResult> EliminarPedido(int id_pedido)
        {
            var pedido = await _context.Pedidos.FindAsync(id_pedido);
            if (pedido == null)
                return NotFound();

            _context.Pedidos.Remove(pedido);
            await _context.SaveChangesAsync();

            return NoContent();
        }


        [HttpGet("menos-vendido")]
        public async Task<ActionResult<List<PrediccionMedicamentoDto>>> GetMedicamentosMenosVendidos()
        {
            var grupos = await _context.Pedidos
                .GroupBy(p => p.medicamento)
                .Select(g => new PrediccionMedicamentoDto
                {
                    medicamento = g.Key,
                    totalVendido = g.Sum(x => x.cantidad),
                    mensaje = "Este medicamento presenta baja demanda."
                })
                .ToListAsync();

            if (grupos.Count == 0)
                return NotFound("No hay suficientes datos para predicción.");

           
            int minVentas = grupos.Min(x => x.totalVendido);

          
            var resultado = grupos.Where(x => x.totalVendido == minVentas).ToList();

            return Ok(resultado);
        }
        [HttpGet("mas-vendido")]
        public async Task<ActionResult<List<PrediccionMedicamentoDto>>> GetMedicamentosMasVendidos()
        {
            var grupos = await _context.Pedidos
                .GroupBy(p => p.medicamento)
                .Select(g => new PrediccionMedicamentoDto
                {
                    medicamento = g.Key,
                    totalVendido = g.Sum(x => x.cantidad),
                    mensaje = "Este medicamento presenta alta demanda."
                })
                .ToListAsync();

            if (grupos.Count == 0)
                return NotFound("No hay suficientes datos para predicción.");

            
            int maxVentas = grupos.Max(x => x.totalVendido);

            
            var resultado = grupos.Where(x => x.totalVendido == maxVentas).ToList();

            return Ok(resultado);
        }


        [HttpGet("bajo-stock")]
        public async Task<ActionResult<List<PrediccionMedicamentoDto>>> GetAlertasBajoStock()
        {
            var limite = 10;

            var consulta = await _context.Medicamentos
                .Where(m => m.cantidad_disponible <= limite)
                .Select(m => new PrediccionMedicamentoDto
                {
                    medicamento = m.nombre,
                    totalVendido = m.cantidad_disponible,
                    mensaje = "Advertencia: pocas existencias disponibles."
                })
                .ToListAsync();

            if (!consulta.Any())
                return NotFound("No hay medicamentos con bajo stock.");

            return Ok(consulta);
        }
    }
}

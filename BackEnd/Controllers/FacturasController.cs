using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FacturasAPI.Data;
using FacturasAPI.DTOs;

namespace FacturasAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class FacturasController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public FacturasController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Facturas
        [HttpGet]
        public async Task<ActionResult<IEnumerable<FacturaDto>>> GetFacturas()
        {
            var facturas = await _context.Facturas
                .OrderByDescending(f => f.Fecha)
                .Select(f => new FacturaDto
                {
                    Id = f.Id,
                    Clave = f.Clave,
                    Nombre = f.Nombre,
                    Fecha = f.Fecha
                })
                .ToListAsync();

            return Ok(facturas);
        }

        // GET: api/Facturas/5
        [HttpGet("{id}")]
        public async Task<ActionResult<FacturaDto>> GetFactura(int id)
        {
            var factura = await _context.Facturas.FindAsync(id);

            if (factura == null)
            {
                return NotFound(new { message = $"Factura con ID {id} no encontrada" });
            }

            var facturaDto = new FacturaDto
            {
                Id = factura.Id,
                Clave = factura.Clave,
                Nombre = factura.Nombre,
                Fecha = factura.Fecha
            };

            return Ok(facturaDto);
        }

        // POST: api/Facturas
        [HttpPost]
        public async Task<ActionResult<FacturaDto>> CreateFactura([FromBody] FacturaDto facturaDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Verificar si la clave ya existe
            var claveExists = await _context.Facturas
                .AnyAsync(f => f.Clave == facturaDto.Clave);

            if (claveExists)
            {
                return Conflict(new { message = "Ya existe una factura con esta clave" });
            }

            var factura = new Models.Factura
            {
                Clave = facturaDto.Clave,
                Nombre = facturaDto.Nombre,
                Fecha = facturaDto.Fecha
            };

            _context.Facturas.Add(factura);
            await _context.SaveChangesAsync();

            facturaDto.Id = factura.Id;

            return CreatedAtAction(nameof(GetFactura), new { id = factura.Id }, facturaDto);
        }

        // PUT: api/Facturas/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateFactura(int id, [FromBody] FacturaDto facturaDto)
        {
            if (id != facturaDto.Id)
            {
                return BadRequest(new { message = "El ID de la URL no coincide con el ID del cuerpo" });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var factura = await _context.Facturas.FindAsync(id);

            if (factura == null)
            {
                return NotFound(new { message = $"Factura con ID {id} no encontrada" });
            }

            // Verificar si la clave ya existe en otra factura
            var claveExists = await _context.Facturas
                .AnyAsync(f => f.Clave == facturaDto.Clave && f.Id != id);

            if (claveExists)
            {
                return Conflict(new { message = "Ya existe otra factura con esta clave" });
            }

            factura.Clave = facturaDto.Clave;
            factura.Nombre = facturaDto.Nombre;
            factura.Fecha = facturaDto.Fecha;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await FacturaExists(id))
                {
                    return NotFound();
                }
                throw;
            }

            return NoContent();
        }

        // DELETE: api/Facturas/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFactura(int id)
        {
            var factura = await _context.Facturas.FindAsync(id);

            if (factura == null)
            {
                return NotFound(new { message = $"Factura con ID {id} no encontrada" });
            }

            _context.Facturas.Remove(factura);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private async Task<bool> FacturaExists(int id)
        {
            return await _context.Facturas.AnyAsync(e => e.Id == id);
        }
    }
}

using Application.Interfaces;
using Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace reserva_salas_backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ReservasController : ControllerBase
    {
        private readonly IReservaService _reservaService;

        public ReservasController(IReservaService reservaService)
        {
            _reservaService = reservaService;
        }

        [HttpGet]
        public async Task<IActionResult> Get() =>
            Ok(await _reservaService.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var reserva = await _reservaService.GetByIdAsync(id);
            if (reserva == null) return NotFound();
            return Ok(reserva);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Reserva reserva)
        {
            var sucesso = await _reservaService.CreateAsync(reserva);
            if (!sucesso) return BadRequest("Conflito de horários");
            return Ok(reserva);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, Reserva reserva)
        {
            reserva.Id = id;
            var sucesso = await _reservaService.UpdateAsync(reserva);
            if (!sucesso) return BadRequest("Conflito de horários");
            return Ok(reserva);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _reservaService.DeleteAsync(id);
            return NoContent();
        }
    }
}

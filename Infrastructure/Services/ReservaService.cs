using Application.dtos;
using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;

namespace Application.Services
{
    public class ReservaService : IReservaService
    {
        private readonly AppDbContext _context;

        public ReservaService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Reserva>> GetAllAsync() =>
            await _context.Reservas.ToListAsync();

        public async Task<Reserva> GetByIdAsync(Guid id) =>
            await _context.Reservas.FindAsync(id);

        public async Task<bool> CreateAsync(Reserva reserva)
        {
            if (await ExisteConflito(reserva))
                return false;

            _context.Reservas.Add(reserva);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateAsync(Reserva reserva)
        {
            if (await ExisteConflito(reserva))
                return false;

            _context.Reservas.Update(reserva);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task DeleteAsync(Guid id)
        {
            var reserva = await _context.Reservas.FindAsync(id);
            if (reserva != null)
            {
                _context.Reservas.Remove(reserva);
                await _context.SaveChangesAsync();
            }
        }

        private async Task<bool> ExisteConflito(Reserva reserva)
        {
            return await _context.Reservas.AnyAsync(r =>
                r.Local == reserva.Local &&
                r.Sala == reserva.Sala &&
                r.Id != reserva.Id &&
                ((reserva.DataHoraInicio >= r.DataHoraInicio && reserva.DataHoraInicio < r.DataHoraFim) ||
                 (reserva.DataHoraFim > r.DataHoraInicio && reserva.DataHoraFim <= r.DataHoraFim) ||
                 (reserva.DataHoraInicio <= r.DataHoraInicio && reserva.DataHoraFim >= r.DataHoraFim))
            );
        }
    }
}

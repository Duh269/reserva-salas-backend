using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IReservaService
    {
        Task<List<Reserva>> GetAllAsync();
        Task<Reserva> GetByIdAsync(Guid id);
        Task<bool> CreateAsync(Reserva reserva);
        Task<bool> UpdateAsync(Reserva reserva);
        Task DeleteAsync(Guid id);
    }
}

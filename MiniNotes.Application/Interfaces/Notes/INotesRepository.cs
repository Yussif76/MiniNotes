using MiniNotes.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniNotes.Application.Interfaces.Notes
{
    public interface INotesRepository
    {
        Task<Note> CreateAsync(Note note);
        Task<List<Note>> GetAllAsync( string userId);
        Task<Note?> GetByIdAsync(int id, string userId);
        Task<Note> UpdateAsync(Note note);
        Task DeleteAsync(Note note);
    }
}

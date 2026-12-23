using Microsoft.EntityFrameworkCore;
using MiniNotes.Application.Interfaces.Notes;
using MiniNotes.Domain.Entities;
using MiniNotes.Infrastructure.Data;

namespace MiniNotes.Infrastructure.Repositories
{
    public class NotesRepository(AppDbContext context) : INotesRepository
    {
        private readonly AppDbContext _context = context;


        public async Task<Note> CreateAsync(Note note)
        {
            await _context.AddAsync(note);
            await _context.SaveChangesAsync();
            return note;
        }

        public async Task DeleteAsync(Note note)
        {
            _context.Remove(note);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Note>> GetAllAsync(string userId)
        {
            return await _context.Notes
                .Where(n => n.UserId == userId)
                .ToListAsync();
        }

        public async Task<Note?> GetByIdAsync(int id, string userId)
        {
            return await _context.Notes
                .FirstOrDefaultAsync(n => n.Id == id && n.UserId == userId);
        }

        public async Task<Note> UpdateAsync(Note note)
        {
            await _context.SaveChangesAsync();
            return note;
        }

        public async Task<List<Note>> GetByNameAsync(string noteName, string userId)
        {
            return await _context.Notes
                .AsNoTracking()
                .Where(n => n.Title.Contains(noteName) && n.UserId == userId)
                .OrderByDescending(n => n.Id)
                .ToListAsync();
        }

        async Task<List<Note>> INotesRepository.GetAllForAdmin()
        {
            return await _context.Notes
                .AsNoTracking()
                .Include(n=>n.User)
                .ToListAsync();
        }
    }
}

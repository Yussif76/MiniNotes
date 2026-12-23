using MiniNotes.Domain.Entities;


namespace MiniNotes.Application.Interfaces.Notes
{
    public interface INotesRepository
    {
        Task<Note> CreateAsync(Note note);
        Task<List<Note>> GetAllAsync(string userId);
        Task<Note?> GetByIdAsync(int id, string userId);
        Task<Note> UpdateAsync(Note note);
        Task DeleteAsync(Note note);

        Task<List<Note>> GetByNameAsync(string noteName, string userId);

        Task<List<Note>> GetAllForAdmin();
    }
}

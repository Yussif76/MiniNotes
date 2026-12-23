using MiniNotes.Application.Dtos.Notes;


namespace MiniNotes.Application.Interfaces.Notes
{
    public interface INoteService
    {
        Task<NotesResponeDto> CreateAsync(CreateNoteDto createNoteDto, string userId);
        Task<List<NotesResponeDto>> GetAllAsync(string userId);
        Task<NotesResponeDto?> GetByIdAsync(int id, string userId);
        Task<NotesResponeDto?> UpdateAsync(int id, UpdateNoteDto updateNoteDto, string userId);
        Task<bool> DeleteAsync(int id, string userId);
        Task<List<NotesResponeDto>> GetByNameAsync(string noteName, string userId);

        Task<List<NotesResponseForAdmin>> GetAllForAdmin();
    }
}

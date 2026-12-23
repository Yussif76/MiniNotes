using MiniNotes.Application.Dtos.Notes;
using MiniNotes.Application.Interfaces.Notes;
using MiniNotes.Domain.Entities;


namespace MiniNotes.Application.Services
{
    public class NoteService(INotesRepository notesRepository) : INoteService
    {
        private readonly INotesRepository _notesRepository = notesRepository;

        public async Task<NotesResponeDto> CreateAsync(CreateNoteDto createNoteDto, string userId)
        {
            ValidationInput(createNoteDto.Title, createNoteDto.Content);
            var note = new Note
            {
                Title = createNoteDto.Title,
                Content = createNoteDto.Content,
                UserId = userId
            };
            var createdNote = await _notesRepository.CreateAsync(note);
            return MapToResponeDto(createdNote);
        }

        public async Task<bool> DeleteAsync(int id, string userId)
        {
            var note = await _notesRepository.GetByIdAsync(id, userId);
            if (note == null)
            {
                return false;
            }
            await _notesRepository.DeleteAsync(note);
            return true;
        }

        public async Task<List<NotesResponeDto>> GetAllAsync(string userId)
        {
            var notes = await _notesRepository.GetAllAsync(userId);
            return notes.Select(note => MapToResponeDto(note)).ToList();
        }

        public async Task<NotesResponeDto?> GetByIdAsync(int id, string userId)
        {
            var note = await _notesRepository.GetByIdAsync(id, userId);
            if (note == null)
            {
                return null;
            }
            return MapToResponeDto(note);
        }

        public async Task<NotesResponeDto?> UpdateAsync(int id, UpdateNoteDto updateNoteDto, string userId)
        {
            //ValidationInput(updateNoteDto.Title, updateNoteDto.Content);
            var note = await _notesRepository.GetByIdAsync(id, userId);
            if (note == null) return null;

            note.Title = updateNoteDto.Title ?? note.Title;
            note.Content = updateNoteDto.Content ?? note.Content;
            await _notesRepository.UpdateAsync(note);
            return MapToResponeDto(note);
        }



        private static NotesResponeDto MapToResponeDto(Note note)
        {
            return new NotesResponeDto
            {
                Id = note.Id,
                Title = note.Title,
                Content = note.Content
            };
        }
        private static void ValidationInput(string title, string content)
        {
            if (string.IsNullOrWhiteSpace(title) || title == "string")
            {
                throw new ArgumentException("Enter a Valid Title ", nameof(title));
            }
            if (string.IsNullOrWhiteSpace(content) || content == "string")
            {
                throw new ArgumentException("Enter a Valid Content ", nameof(content));
            }
        }

        public async Task<List<NotesResponeDto>> GetByNameAsync(string noteName, string userId)
        {
            if (string.IsNullOrWhiteSpace(noteName))
            {
                throw new ArgumentException("Enter a valid note name");
            }
            var notes = await _notesRepository.GetByNameAsync(noteName.Trim(), userId);
            return notes.Select(note => MapToResponeDto(note)).ToList();
        }

        public async Task<List<NotesResponseForAdmin>> GetAllForAdmin()
        {
            var notes = await _notesRepository.GetAllForAdmin();
            var response = notes.Select(n => new NotesResponseForAdmin
            {
                Title = n.Title,
                Content = n.Content,            
                UserName = n.User.UserName
            }).ToList();
            return response;
        }
    }
}

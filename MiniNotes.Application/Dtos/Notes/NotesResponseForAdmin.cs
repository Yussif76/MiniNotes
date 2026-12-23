
namespace MiniNotes.Application.Dtos.Notes
{
    public class NotesResponseForAdmin
    {
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string? UserName { get; set; }
    }
}


namespace MiniNotes.Application.Dtos.Auth
{
    public class UserCreationResult
    {
        public bool Success { get; set; }
        public List<string> Errors { get; set; } = new();
    } 
}

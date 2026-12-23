using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniNotes.Application.Dtos.Notes;
using MiniNotes.Application.Interfaces.Notes;
using System.Security.Claims;

namespace MiniNotes.Api.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class NotesController(INoteService service) : ControllerBase
    {
        private readonly INoteService _service= service;
        private string GetUserId()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrWhiteSpace(userId))
            {
                throw new UnauthorizedAccessException("Invalid");
            }
            return userId;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateNoteDto dto)
        {
            try
            {
                var userId = GetUserId();
                var response = await _service.CreateAsync(dto, userId);
                return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }      

        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var userId = GetUserId();
            var response = await _service.GetAllAsync(userId);
            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var userId = GetUserId();
            var response = await _service.GetByIdAsync(id, userId);
            if (response == null)
            {
                return NotFound();
            }
            return Ok(response);

        }

        [HttpPut("{id}")]
        public async Task<ActionResult<NotesResponeDto>> Update(int id, UpdateNoteDto dto)
        {
            try
            {
                var userId = GetUserId();
                var updatedNote = await _service.UpdateAsync(id, dto, userId);
                if (updatedNote == null)
                {
                    return NotFound();
                }

                return Ok(updatedNote);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = GetUserId();
            var response = await _service.DeleteAsync(id, userId);
            if(!response)
            {
                return NotFound();
            }
            return NoContent();
        }

        [HttpGet("name")]
        public async Task<IActionResult> Search(string noteName)
        {
            try
            {
                var userId = GetUserId();
                var response = await _service.GetByNameAsync(noteName, userId);
                return Ok(response);
            }
            catch(ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        [Authorize(Roles ="Admin")]
        [HttpGet("admin/all")]
        public async Task<IActionResult> GetAllForAdmin()
        {
            var response = await _service.GetAllForAdmin();
            return Ok(response);
        }



    }
}

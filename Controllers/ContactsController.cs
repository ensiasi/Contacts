using Contacts.Data;
using Contacts.Extensions;
using Contacts.Models;
using Contacts.Models.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Contacts.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ContactsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ContactsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ContactResponseDto>>> GetContacts()
        {
            var contactDtos = await _context.Contacts
                .AsNoTracking()
                .Select(c => ToResponseDto(c))
                .ToListAsync();

            return Ok(contactDtos);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ContactResponseDto>> GetContact(int id)
        {
            var contact = await _context.Contacts.FindAsync(id);
            if (contact == null)
            {
                return NotFound();
            }

            return Ok(ToResponseDto(contact));
        }

        [HttpPost]
        public async Task<ActionResult<ContactResponseDto>> CreateContact([FromBody] ContactCreateDto contactDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var ownerId = User.GetUserId() ?? "demo-user-id";
            var contact = new Contact
            {
                Name = contactDto.Name,
                Email = contactDto.Email,
                Phone = contactDto.Phone,
                Company = contactDto.Company,
                Notes = contactDto.Notes,
                CreatedAt = DateTime.UtcNow,
                OwnerId = ownerId
            };

            _context.Contacts.Add(contact);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetContact), new { id = contact.Id }, ToResponseDto(contact));
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateContact(int id, [FromBody] ContactUpdateDto updateDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var contact = await _context.Contacts.FindAsync(id);
            if (contact == null)
            {
                return NotFound();
            }

            contact.Name = updateDto.Name;
            contact.Email = updateDto.Email;
            contact.Phone = updateDto.Phone;
            contact.Company = updateDto.Company;
            contact.Notes = updateDto.Notes;

            await _context.SaveChangesAsync();
            return Ok(ToResponseDto(contact));
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteContact(int id)
        {
            var contact = await _context.Contacts.FindAsync(id);
            if (contact == null)
            {
                return NotFound();
            }

            _context.Contacts.Remove(contact);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private static ContactResponseDto ToResponseDto(Contact contact)
        {
            return new ContactResponseDto
            {
                Id = contact.Id,
                Name = contact.Name,
                Email = contact.Email,
                Phone = contact.Phone,
                Company = contact.Company,
                Notes = contact.Notes,
                CreatedAt = contact.CreatedAt
            };
        }
    }
}

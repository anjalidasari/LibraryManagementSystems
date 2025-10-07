using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryManagementSystems;
using LibraryManagementSystems.Services;

namespace LibraryManagementSystems.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LibraryController : ControllerBase
    {
        private readonly ILibraryService _libraryService;

        public LibraryController(ILibraryService libraryService)
        {
            _libraryService = libraryService;
        }

        [HttpGet("GetLibraries")]
        public async Task<IActionResult> GetLibraries()
        {
            var libraries = await _libraryService.GetAllLibrariesAsync();
            return Ok(libraries);
        }

        [HttpGet("GetLibraryById")]
        public async Task<IActionResult> GetLibraryById(int id)
        {
            var library = await _libraryService.GetLibraryByIdAsync(id);
            if (library == null)
                return NotFound();

            return Ok(library);
        }

        [HttpPost("AddLibrary")]
        public async Task<IActionResult> AddLibrary(Library library)
        {
            var addedLibrary = await _libraryService.AddLibraryAsync(library);
            return CreatedAtAction(nameof(GetLibraryById), new { id = addedLibrary.LibraryId }, addedLibrary);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateLibrary(int id, Library library)
        {
            var updated = await _libraryService.UpdateLibraryAsync(id, library);
            if (updated == null)
                return NotFound();

            return Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLibrary(int id)
        {
            await _libraryService.DeleteLibraryAsync(id);
            return NoContent();
        }
    }
}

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
    public class BookController : ControllerBase
    {
        private readonly IBookService _bookService;

        public BookController(IBookService bookService)
        {
            _bookService = bookService;
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAllBooks()
        {
            var books = await _bookService.GetAllBooksAsync();
            return Ok(books);
        }

        [HttpGet("GetById")]
        public async Task<IActionResult> GetByIdBook(int id)
        {
            var book = await _bookService.GetBookByIdAsync(id);
            if (book == null)
                return NotFound();
            return Ok(book);
        }

        [HttpPost("AddBook")]
        public async Task<IActionResult> AddBook([FromBody]Book book)
        {
            if (book == null)
                return BadRequest("Book data is required.");

            await _bookService.AddBookAsync(book);
            return Ok(book);
        }

        [HttpPut("UpdateBook")]
        public async Task<IActionResult> UpdateBook(int id, [FromBody] Book book)
        {
                await _bookService.UpdateBookAsync(id, book);
                return Ok(new { message = "Book updated successfully" }); 
            
        }


        [HttpDelete("DeleteBook")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            await _bookService.DeleteBookAsync(id);
            return NoContent();
        }
    }
}

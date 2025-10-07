using LibraryManagementSystem.Repositories;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystems.Repositories
{
    public class BookRepository : IBookRepository
    {
        private readonly LibraryContext _context;

        public BookRepository(LibraryContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Book>> GetAllAsync()
        {
            try
            {
                return await _context.Books.Include(b => b.BorrowedBy).ToListAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetAllAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<Book> GetByIdAsync(int id)
        {
            try
            {
                return await _context.Books.Include(b => b.BorrowedBy).FirstOrDefaultAsync(b => b.BookId == id);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetByIdAsync: {ex.Message}");
                throw;
            }
        }

        public async Task AddAsync(Book book)
        {
            try
            {
                _context.Books.Add(book);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in AddAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<Book?> UpdateBookAsync(int id, Book updatedBook)
        {
            try
            {
                var existingBook = await _context.Books.FirstOrDefaultAsync(b => b.BookId == id);
                if (existingBook == null)
                    return null;

                existingBook.Title = updatedBook.Title;
                existingBook.Author = updatedBook.Author;
                existingBook.ISBN = updatedBook.ISBN;
                existingBook.IsAvailable = updatedBook.IsAvailable;
                existingBook.BorrowedByMemberId = updatedBook.BorrowedByMemberId;

                await _context.SaveChangesAsync();
                return existingBook;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in UpdateBookAsync: {ex.Message}");
                throw;
            }
        }

        public async Task DeleteAsync(int id)
        {
            try
            {
                var book = await _context.Books.FindAsync(id);
                if (book != null)
                {
                    _context.Books.Remove(book);
                    await _context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in DeleteAsync: {ex.Message}");
                throw;
            }
        }
    }
}

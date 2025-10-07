using LibraryManagementSystem.Repositories;
using LibraryManagementSystems;

namespace LibraryManagementSystem.Repositories
{
    public interface IBookRepository
    {
        Task<IEnumerable<Book>> GetAllAsync();
        Task<Book?> GetByIdAsync(int id);
        Task AddAsync(Book book);
        Task<Book?> UpdateBookAsync(int id, Book updatedBook);
            Task DeleteAsync(int id);
    }
}

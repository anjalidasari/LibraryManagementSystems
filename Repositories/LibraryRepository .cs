using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystems.Repositories
{
    public class LibraryRepository : ILibraryRepository
    {
        private readonly LibraryContext _context;

        public LibraryRepository(LibraryContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Library>> GetAllLibrariesAsync()
        {
            try
            {
                return await _context.Libraries
                                     .Include(l => l.Books)
                                     .Include(l => l.Members)
                                     .ToListAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetAllLibrariesAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<Library?> GetLibraryByIdAsync(int id)
        {
            try
            {
                return await _context.Libraries
                                     .Include(l => l.Books)
                                     .Include(l => l.Members)
                                     .FirstOrDefaultAsync(l => l.LibraryId == id);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetLibraryByIdAsync: {ex.Message}");
                throw;
            }
        }

        public async Task AddLibraryAsync(Library library)
        {
            try
            {
                _context.Libraries.Add(library);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in AddLibraryAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<Library?> UpdateLibraryAsync(int id, Library updatedLibrary)
        {
            try
            {
                var existingLibrary = await _context.Libraries
                    .FirstOrDefaultAsync(l => l.LibraryId == id);

                if (existingLibrary == null)
                    return null;

                existingLibrary.LibraryName = updatedLibrary.LibraryName;
                existingLibrary.Location = updatedLibrary.Location;

                await _context.SaveChangesAsync();
                return existingLibrary;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in UpdateLibraryAsync: {ex.Message}");
                throw;
            }
        }

        public async Task DeleteLibraryAsync(int id)
        {
            try
            {
                var library = await _context.Libraries.FindAsync(id);
                if (library != null)
                {
                    _context.Libraries.Remove(library);
                    await _context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in DeleteLibraryAsync: {ex.Message}");
                throw;
            }
        }
    }
}

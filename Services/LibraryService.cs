using LibraryManagementSystems.Repositories;

namespace LibraryManagementSystems.Services
{
    public class LibraryService : ILibraryService
    {
        private readonly ILibraryRepository _libraryRepository;

        public LibraryService(ILibraryRepository libraryRepository)
        {
            _libraryRepository = libraryRepository;
        }

        public async Task<IEnumerable<Library>> GetAllLibrariesAsync()
        {
            return await _libraryRepository.GetAllLibrariesAsync();
        }

        public async Task<Library?> GetLibraryByIdAsync(int id)
        {
            return await _libraryRepository.GetLibraryByIdAsync(id);
        }

        public async Task<Library> AddLibraryAsync(Library library)
        {
            await _libraryRepository.AddLibraryAsync(library);
            return library;
        }
        public async Task<Library?> UpdateLibraryAsync(int id, Library library)
        {
            return await _libraryRepository.UpdateLibraryAsync(id, library);
        }

        public async Task DeleteLibraryAsync(int id)
        {
            await _libraryRepository.DeleteLibraryAsync(id);
        }
    }
}

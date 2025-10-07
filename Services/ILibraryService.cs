namespace LibraryManagementSystems.Services
{
    public interface ILibraryService
    {
        Task<IEnumerable<Library>> GetAllLibrariesAsync();
        Task<Library?> GetLibraryByIdAsync(int id);
        Task<Library> AddLibraryAsync(Library library);
        Task<Library?> UpdateLibraryAsync(int id, Library library);
        Task DeleteLibraryAsync(int id);
    }
}

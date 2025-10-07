namespace LibraryManagementSystems.Repositories
{
    public interface ILibraryRepository
    {
        Task<IEnumerable<Library>> GetAllLibrariesAsync();
        Task<Library?> GetLibraryByIdAsync(int id);
        Task AddLibraryAsync(Library library);
        Task<Library?> UpdateLibraryAsync(int id, Library library);
        Task DeleteLibraryAsync(int id);
    }
}

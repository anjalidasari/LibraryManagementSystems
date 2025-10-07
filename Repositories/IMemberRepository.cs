namespace LibraryManagementSystems.Repositories
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllMembersAsync();
        Task<Member?> GetMemberByIdAsync(int id);
        Task AddMemberAsync(Member member);
        Task<Member?> UpdateMemberAsync(int id, Member member);
        Task DeleteMemberAsync(int id);
    }
}

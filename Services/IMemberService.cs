namespace LibraryManagementSystems.Services
{
    public interface IMemberService
    {
        Task<IEnumerable<Member>> GetAllMembersAsync();
        Task<Member?> GetMemberByIdAsync(int id);
        Task<Member> AddMemberAsync(Member member);
        Task<Member?> UpdateMemberAsync(int id, Member member);
        Task DeleteMemberAsync(int id);
    }
}

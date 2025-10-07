using LibraryManagementSystems.Repositories;

namespace LibraryManagementSystems.Services
{
    public class MemberService:IMemberService
    {
        private readonly IMemberRepository _memberRepository;

        public MemberService(IMemberRepository memberRepository)
        {
            _memberRepository = memberRepository;
        }

        public async Task<IEnumerable<Member>> GetAllMembersAsync()
        {
            return await _memberRepository.GetAllMembersAsync();
        }

        public async Task<Member?> GetMemberByIdAsync(int id)
        {
            return await _memberRepository.GetMemberByIdAsync(id);
        }

        public async Task<Member> AddMemberAsync(Member member)
        {
            await _memberRepository.AddMemberAsync(member);
            return member;
        }
        public async Task<Member?> UpdateMemberAsync(int id, Member member)
        {
            return await _memberRepository.UpdateMemberAsync(id, member);
        }

        public async Task DeleteMemberAsync(int id)
        {
            await _memberRepository.DeleteMemberAsync(id);
        }
    }
}

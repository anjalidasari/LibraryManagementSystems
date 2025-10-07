using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystems.Repositories
{
    public class MemberRepository : IMemberRepository
    {
        private readonly LibraryContext _context;

        public MemberRepository(LibraryContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Member>> GetAllMembersAsync()
        {
            try
            {
                return await _context.Members
                                     .Include(m => m.BorrowedBooks)
                                     .ToListAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetAllMembersAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<Member?> GetMemberByIdAsync(int id)
        {
            try
            {
                return await _context.Members
                                     .Include(m => m.BorrowedBooks)
                                     .FirstOrDefaultAsync(m => m.MemberId == id);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetMemberByIdAsync: {ex.Message}");
                throw;
            }
        }

        public async Task AddMemberAsync(Member member)
        {
            try
            {
                _context.Members.Add(member);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in AddMemberAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<Member?> UpdateMemberAsync(int id, Member updatedMember)
        {
            try
            {
                var existingMember = await _context.Members
                                                   .Include(m => m.BorrowedBooks)
                                                   .FirstOrDefaultAsync(m => m.MemberId == id);

                if (existingMember == null)
                    return null;

                existingMember.Name = updatedMember.Name;
                existingMember.Email = updatedMember.Email;
                existingMember.JoinedDate = updatedMember.JoinedDate;

                await _context.SaveChangesAsync();
                return existingMember;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in UpdateMemberAsync: {ex.Message}");
                throw;
            }
        }

        public async Task DeleteMemberAsync(int id)
        {
            try
            {
                var member = await _context.Members.FindAsync(id);
                if (member != null)
                {
                    _context.Members.Remove(member);
                    await _context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in DeleteMemberAsync: {ex.Message}");
                throw;
            }
        }
    }
}

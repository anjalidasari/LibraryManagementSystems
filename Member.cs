using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystems
{
    public class Member
    {
        public int MemberId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime JoinedDate { get; set; }

        public List<Book>? BorrowedBooks { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystems
{
    public class Library
    {
        [Key]
        public int LibraryId { get; set; }

        public string LibraryName { get; set; }

        public string Location { get; set; }

        public ICollection<Book> Books { get; set; }
        public ICollection<Member> Members { get; set; }
    }
}

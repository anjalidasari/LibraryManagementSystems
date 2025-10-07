using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace LibraryManagementSystems
{
    public class LibraryContext : DbContext
    {
        public LibraryContext(DbContextOptions<LibraryContext> options)
            : base(options) { }

        public DbSet<Book> Books { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<Library> Libraries { get; set; }
    }
}

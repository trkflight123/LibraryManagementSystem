using LibraryManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Data
{
    public class LibraryDbContext : DbContext
    {
        public DbSet<Book> Books => Set<Book>();
        public DbSet<Author> Authors => Set<Author>();
        public DbSet<Member> Members => Set<Member>();
        public DbSet<StudentMember> StudentMembers => Set<StudentMember>();
        public DbSet<FacultyMember> FacultyMembers => Set<FacultyMember>();
        public DbSet<GuestMember> GuestMembers => Set<GuestMember>();
        public DbSet<Loan> Loans => Set<Loan>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=library.db");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Book>()
                .HasIndex(b => b.Isbn)
                .IsUnique();

            modelBuilder.Entity<Book>()
                .HasMany(b => b.Authors)
                .WithMany(a => a.Books)
                .UsingEntity(j => j.ToTable("BookAuthors"));

            modelBuilder.Entity<Book>()
                .Property(b => b.RowVersion)
                .IsConcurrencyToken();

            modelBuilder.Entity<Member>()
                .HasDiscriminator<string>("MemberType")
                .HasValue<StudentMember>("Student")
                .HasValue<FacultyMember>("Faculty")
                .HasValue<GuestMember>("Guest");

            modelBuilder.Entity<Loan>()
                .HasOne(l => l.Book)
                .WithMany()
                .HasForeignKey(l => l.BookId);

            modelBuilder.Entity<Loan>()
                .HasOne(l => l.Member)
                .WithMany()
                .HasForeignKey(l => l.MemberId);
        }

        public override int SaveChanges()
        {
            UpdateBookRowVersions();
            return base.SaveChanges();
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            UpdateBookRowVersions();
            return await base.SaveChangesAsync(cancellationToken);
        }

        private void UpdateBookRowVersions()
        {
            var modifiedBooks = ChangeTracker.Entries<Book>()
                .Where(e => e.State == EntityState.Modified);

            foreach (var entry in modifiedBooks)
            {
                entry.Entity.RowVersion++;
            }
        }
    }
}
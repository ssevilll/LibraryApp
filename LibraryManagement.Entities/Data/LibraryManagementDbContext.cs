using LibraryManagement.DataAccess.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.DataAccess.Data
{
    public class LibraryManagementDbContext : IdentityDbContext<AppUser>
    {
        public LibraryManagementDbContext(DbContextOptions<LibraryManagementDbContext> options)
            : base(options)
        {
        }

        public DbSet<Book> Books { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<Library> Libraries { get; set; }
        public DbSet<Genre> Genres { get; set; }
        public DbSet<Image> Images { get; set; }
        public DbSet<Language> Languages { get; set; }
        public DbSet<BookGenre> BookGenres { get; set; }
        public DbSet<BookLanguage> BookLanguages { get; set; }
        public DbSet<Librarian> Librarians { get; set; }
        public DbSet<AppUser> Users { get; set; }
        public DbSet<Subscriber> Subscribers { get; set; }
        public DbSet<Borrowing> Borrowings { get; set; }
        public DbSet<Announcement> Announcements { get; set; }
        public DbSet<RoomReservation> RoomReservations { get; set; }
        public DbSet<StudyRoom> StudyRooms { get; set; }
        public DbSet<Gallery> Galleries { get; set; }
        public DbSet<EmailVerification> EmailVerifications { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<Shelf> Shelves { get; set; }
        public DbSet<ShelfBook> ShelfBooks { get; set; }
        public DbSet<Conversation> Conversations { get; set; }
        public DbSet<Message> Messages { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Conversation>()
                .HasOne(c => c.Member)
                .WithMany(u => u.MemberConversations)
                .HasForeignKey(c => c.MemberId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Conversation>()
                .HasOne(c => c.Librarian)
                .WithMany(u => u.LibrarianConversations)
                .HasForeignKey(c => c.LibrarianId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Message>()
                .HasOne(m => m.Conversation)
                .WithMany(c => c.Messages)
                .HasForeignKey(m => m.ConversationId);

            modelBuilder.Entity<Message>()
                .HasOne(m => m.Sender)
                .WithMany(u => u.MessagesSent)
                .HasForeignKey(m => m.SenderId)
                .OnDelete(DeleteBehavior.Restrict);

            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(LibraryManagementDbContext).Assembly);
        }
    }
}

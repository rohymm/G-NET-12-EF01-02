using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection.Emit;

namespace EFCoreAssignment
{
    class Program
    {
        static void Main(string[] args)
        {
         

            /*
            // =================================================================
            // CASE STUDY 1: BOOKSTORE
            // =================================================================
            Console.WriteLine(">>> RUNNING BOOKSTORE DB SETUP <<<");
            using var bookContext = new BookstoreContext();
            
            // bookContext.Database.EnsureDeleted();
            bookContext.Database.EnsureCreated();
            
            Console.WriteLine("Bookstore Database created successfully!\n");

            // =================================================================
            // CASE STUDY 2: EVENTHUB
            // =================================================================
            Console.WriteLine(">>> RUNNING EVENTHUB DB SETUP <<<");
            using var eventContext = new EventHubContext();
            
            // eventContext.Database.EnsureDeleted();
            eventContext.Database.EnsureCreated();
            
            Console.WriteLine("EventHub Database created successfully!");
            */
        }
    }

    // =================================================================
    // CASE STUDY 1: BOOKSTORE (Conventions Only)
    // =================================================================

    public class Book
    {
        public int BookNumber { get; set; }
        public string Title { get; set; }
        public string Isbn { get; set; }
        public decimal Price { get; set; }
        public int NumberOfPages { get; set; }
        public int PublishYear { get; set; }
        public bool InStock { get; set; }

        public int AuthorId { get; set; }
        public Author author { get; set; }

        public int CategoryId { get; set; }
        public Category Category { get; set; }
    }

    public class Author
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Biography { get; set; }
        public DateTime DateOfBirth { get; set; }

        public ICollection<Book> Books { get; set; }
    }

    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }

        public ICollection<Book> Books { get; set; } = new List<Book>();
    }

    public class BookstoreContext : DbContext
    {
        public DbSet<Book> Books { get; set; }
        public DbSet<Author> Authors { get; set; }
        // going to leave Category out of here, it should map automatically

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=myServerAddress;Database=BookstoreDB;Trusted_Connection=True;");
        }
    }


    // =================================================================
    // CASE STUDY 2: EVENTHUB
    // =================================================================

    // --- 1. DATA ANNOTATIONS ---
    [Table("Organizers")]
    public class Organizer
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        public string CompanyName { get; set; }

        [Required]
        public bool IsVerified { get; set; }

        public Profile Profile { get; set; }
        public ICollection<Event> Events { get; set; } = new List<Event>();
    }

    [Table("Profiles")]
    public class Profile
    {
        [ForeignKey("Organizer")]
        public int OrganizerId { get; set; }

        [MaxLength(500)]
        public string Biography { get; set; }

        public string Website { get; set; }
        public string LogoUrl { get; set; }

        public Organizer Organizer { get; set; }
    }

    // --- 2. INLINE FLUENT API ---
    public class Event
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int MaxAttendees { get; set; }

        public int OrganizerId { get; set; }
        public Organizer Organizer { get; set; }

        public int ParentEventId { get; set; }
        public Event ParentEvent { get; set; }
        public ICollection<Event> Sessions { get; set; } = new List<Event>();

        public ICollection<EventRegistration> Registrations { get; set; } = new List<EventRegistration>();
    }

    public class EventRegistration
    {
        public int EventId { get; set; }
        public Event Event { get; set; }

        public int AttendeeId { get; set; }
        public Attendee Attendee { get; set; }

        public string Note { get; set; }
        public DateTime RegistrationDate { get; set; }
    }

    // --- 3. SEPARATE CONFIG CLASSES ---
    public class Attendee
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }

        public Address HomeAddress { get; set; }

        public Badge Badge { get; set; }
        public ICollection<EventRegistration> Registrations { get; set; } = new List<EventRegistration>();
    }

    public class Address
    {
        public string Street { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public string PostalCode { get; set; }
    }

    public class Badge
    {
        public int Id { get; set; }
        public string Number { get; set; }
        public DateTime IssueDate { get; set; }
        public string Tier { get; set; }

        public int AttendeeId { get; set; }
        public Attendee Attendee { get; set; }
    }

    public class AttendeeConfiguration : IEntityTypeConfiguration<Attendee>
    {
        public void Configure(EntityTypeBuilder<Attendee> builder)
        {
            builder.ToTable("Attendees");
            builder.Property(a => a.FullName).IsRequired().HasMaxLength(150);

            builder.HasOne(a => a.HomeAddress).WithOne().HasForeignKey<Address>("AttendeeId");
        }
    }

    public class BadgeConfiguration : IEntityTypeConfiguration<Badge>
    {
        public void Configure(EntityTypeBuilder<Badge> builder)
        {
            builder.ToTable("Badges");
            builder.HasKey(b => b.Id);
            builder.Property(b => b.Number).HasMaxLength(50);
        }
    }

    // --- 4. DATABASE CONTEXT ---
    public class EventHubContext : DbContext
    {
        public DbSet<Organizer> Organizers { get; set; }
        public DbSet<Profile> Profiles { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<Attendee> Attendees { get; set; }
        public DbSet<Badge> Badges { get; set; }
        public DbSet<EventRegistration> EventRegistrations { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=EventHubDb;Trusted_Connection=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Event>().ToTable("Events");
            modelBuilder.Entity<Event>().HasKey(e => e.Id);
            modelBuilder.Entity<Event>().Property(e => e.Title).IsRequired().HasMaxLength(200);

            // configuring parent event
            modelBuilder.Entity<Event>()
                .HasOne(e => e.ParentEvent)
                .WithOne()
                .HasForeignKey<Event>(e => e.ParentEventId);

            // making the shadow property
            modelBuilder.Entity<Event>().Property<DateTime>("CreatedDate");

            modelBuilder.Entity<EventRegistration>().ToTable("EventRegistrations");
            modelBuilder.Entity<EventRegistration>().HasKey(er => er.EventId);
        }

        public override int SaveChanges()
        {
            var entries = ChangeTracker.Entries<Event>();

            foreach (var entry in entries)
            {
                if (entry.State == EntityState.Added)
                {
                    entry.CurrentValues["CreatedDate"] = DateTime.Now;
                }
                else if (entry.State == EntityState.Modified)
                {
                    entry.CurrentValues["LastModifiedDate"] = DateTime.Now;
                }
            }
            return 1;
        }
    }
}
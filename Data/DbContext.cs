using Microsoft.EntityFrameworkCore;
using Web_API_for_Contacts_2._0.Models;

namespace Web_API_for_Contacts_2._0.Data
{
    public class ContactsDbContext(DbContextOptions<ContactsDbContext> options) : DbContext(options)
    {
        public DbSet<Person> Persons { get; set; }
        public DbSet<Country> Countries { get; set; }
        public DbSet<Profession> Professions { get; set; }
        public DbSet<Hobby> Hobbies { get; set; }
        public DbSet<PersonHobby> PersonHobbies { get; set; }
        public DbSet<AppUser> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<AppUser>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<Person>()
                .HasOne(p => p.User)
                .WithMany(u => u.Persons)
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<PersonHobby>()
                .HasKey(ph => new { ph.PersonId, ph.HobbyId });

            modelBuilder.Entity<PersonHobby>()
                .HasOne(ph => ph.Person)
                .WithMany(p => p.PersonHobbies)
                .HasForeignKey(ph => ph.PersonId);

            modelBuilder.Entity<PersonHobby>()
                .HasOne(ph => ph.Hobby)
                .WithMany(h => h.PersonHobbies)
                .HasForeignKey(ph => ph.HobbyId);
        }

    }
}

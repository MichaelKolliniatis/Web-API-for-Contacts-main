using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Web_API_for_Contacts_2._0.Models;

namespace Web_API_for_Contacts_2._0.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(ContactsDbContext db, CancellationToken ct = default)
    {
        if (!await db.Users.AnyAsync(ct))
        {
            var passwordHasher = new PasswordHasher<AppUser>();

            var adminUser = new AppUser
            {
                Email = "admin@contacts.com",
                Role = "Admin"
            };
            adminUser.PasswordHash = passwordHasher.HashPassword(adminUser, "Admin123!");

            var regularUser = new AppUser
            {
                Email = "user@contacts.com",
                Role = "User"
            };
            regularUser.PasswordHash = passwordHasher.HashPassword(regularUser, "User123!");

            await db.Users.AddRangeAsync([adminUser, regularUser], ct);
            await db.SaveChangesAsync(ct);
        }

        var defaultUser = await db.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Email == "user@contacts.com", ct)
            ?? await db.Users.AsNoTracking().FirstAsync(ct);

        if (!await db.Countries.AnyAsync(ct))
        {
            var countries = new List<Country>
            {
                new() { Name = "Greece" },
                new() { Name = "United States" },
                new() { Name = "United Kingdom" },
                new() { Name = "Germany" },
                new() { Name = "France" },
                new() { Name = "Italy" },
                new() { Name = "Spain" },
                new() { Name = "Canada" }
            };

            await db.Countries.AddRangeAsync(countries, ct);
            await db.SaveChangesAsync(ct);
        }

        if (!await db.Professions.AnyAsync(ct))
        {
            var professions = new List<Profession>
            {
                new() { Name = "Software Engineer" },
                new() { Name = "Data Scientist" },
                new() { Name = "Product Manager" },
                new() { Name = "UI/UX Designer" },
                new() { Name = "DevOps Engineer" },
                new() { Name = "Cybersecurity Analyst" },
                new() { Name = "Solutions Architect" },
                new() { Name = "QA Engineer" }
            };

            await db.Professions.AddRangeAsync(professions, ct);
            await db.SaveChangesAsync(ct);
        }

        if (!await db.Hobbies.AnyAsync(ct))
        {
            var hobbies = new List<Hobby>
            {
                new() { Name = "Photography" },
                new() { Name = "Hiking" },
                new() { Name = "Chess" },
                new() { Name = "Guitar" },
                new() { Name = "Cooking" },
                new() { Name = "Cycling" },
                new() { Name = "Reading" },
                new() { Name = "Gaming" }
            };

            await db.Hobbies.AddRangeAsync(hobbies, ct);
            await db.SaveChangesAsync(ct);
        }

        if (!await db.Persons.AnyAsync(ct))
        {
            var countries = await db.Countries.AsNoTracking().OrderBy(c => c.Id).ToListAsync(ct);
            var professions = await db.Professions.AsNoTracking().OrderBy(p => p.Id).ToListAsync(ct);
            var hobbies = await db.Hobbies.AsNoTracking().OrderBy(h => h.Id).ToListAsync(ct);

            if (countries.Count == 0 || professions.Count == 0 || hobbies.Count == 0)
                return;

            int CountryId(int index) => countries[index % countries.Count].Id;
            int ProfessionId(int index) => professions[index % professions.Count].Id;
            int HobbyId(int index) => hobbies[index % hobbies.Count].Id;

            var persons = new List<Person>
            {
                new()
                {
                    FirstName = "Nikos",
                    LastName = "Papadopoulos",
                    Email = "nikos.papadopoulos@example.com",
                    Phone = "+30 694 123 4567",
                    CountryId = CountryId(0),
                    ProfessionId = ProfessionId(0),
                    PersonHobbies =
                    [
                        new PersonHobby { HobbyId = HobbyId(0) },
                        new PersonHobby { HobbyId = HobbyId(2) }
                    ]
                },
                new()
                {
                    FirstName = "Maria",
                    LastName = "Georgiou",
                    Email = "maria.georgiou@example.com",
                    Phone = "+30 697 234 5678",
                    CountryId = CountryId(0),
                    ProfessionId = ProfessionId(1),
                    PersonHobbies =
                    [
                        new PersonHobby { HobbyId = HobbyId(1) },
                        new PersonHobby { HobbyId = HobbyId(6) }
                    ]
                },
                new()
                {
                    FirstName = "John",
                    LastName = "Smith",
                    Email = "john.smith@example.com",
                    Phone = "+1 415 555 0192",
                    CountryId = CountryId(1),
                    ProfessionId = ProfessionId(2),
                    PersonHobbies =
                    [
                        new PersonHobby { HobbyId = HobbyId(3) },
                        new PersonHobby { HobbyId = HobbyId(7) }
                    ]
                },
                new()
                {
                    FirstName = "Emily",
                    LastName = "Clark",
                    Email = "emily.clark@example.com",
                    Phone = "+44 20 7946 0958",
                    CountryId = CountryId(2),
                    ProfessionId = ProfessionId(3),
                    PersonHobbies =
                    [
                        new PersonHobby { HobbyId = HobbyId(0) },
                        new PersonHobby { HobbyId = HobbyId(4) }
                    ]
                },
                new()
                {
                    FirstName = "Lukas",
                    LastName = "Mueller",
                    Email = "lukas.mueller@example.com",
                    Phone = "+49 30 1234 5678",
                    CountryId = CountryId(3),
                    ProfessionId = ProfessionId(4),
                    PersonHobbies =
                    [
                        new PersonHobby { HobbyId = HobbyId(1) },
                        new PersonHobby { HobbyId = HobbyId(5) }
                    ]
                },
                new()
                {
                    FirstName = "Claire",
                    LastName = "Dubois",
                    Email = "claire.dubois@example.com",
                    Phone = "+33 1 42 68 55 00",
                    CountryId = CountryId(4),
                    ProfessionId = ProfessionId(5),
                    PersonHobbies =
                    [
                        new PersonHobby { HobbyId = HobbyId(4) },
                        new PersonHobby { HobbyId = HobbyId(6) }
                    ]
                },
                new()
                {
                    FirstName = "Marco",
                    LastName = "Rossi",
                    Email = "marco.rossi@example.com",
                    Phone = "+39 06 1234 5678",
                    CountryId = CountryId(5),
                    ProfessionId = ProfessionId(6),
                    PersonHobbies =
                    [
                        new PersonHobby { HobbyId = HobbyId(3) },
                        new PersonHobby { HobbyId = HobbyId(5) }
                    ]
                },
                new()
                {
                    FirstName = "Sofia",
                    LastName = "Martinez",
                    Email = "sofia.martinez@example.com",
                    Phone = "+34 91 123 45 67",
                    CountryId = CountryId(6),
                    ProfessionId = ProfessionId(7),
                    PersonHobbies =
                    [
                        new PersonHobby { HobbyId = HobbyId(0) },
                        new PersonHobby { HobbyId = HobbyId(1) }
                    ]
                },
                new()
                {
                    FirstName = "Liam",
                    LastName = "Tremblay",
                    Email = "liam.tremblay@example.com",
                    Phone = "+1 416 555 0148",
                    CountryId = CountryId(7),
                    ProfessionId = ProfessionId(0),
                    PersonHobbies =
                    [
                        new PersonHobby { HobbyId = HobbyId(2) },
                        new PersonHobby { HobbyId = HobbyId(7) }
                    ]
                },
                new()
                {
                    FirstName = "Eleni",
                    LastName = "Karamanli",
                    Email = "eleni.karamanli@example.com",
                    Phone = "+30 698 765 4321",
                    CountryId = CountryId(0),
                    ProfessionId = ProfessionId(3),
                    PersonHobbies =
                    [
                        new PersonHobby { HobbyId = HobbyId(4) },
                        new PersonHobby { HobbyId = HobbyId(6) }
                    ]
                },
                new()
                {
                    FirstName = "David",
                    LastName = "Miller",
                    Email = "david.miller@example.com",
                    Phone = "+1 212 555 0173",
                    CountryId = CountryId(1),
                    ProfessionId = ProfessionId(4),
                    PersonHobbies =
                    [
                        new PersonHobby { HobbyId = HobbyId(5) },
                        new PersonHobby { HobbyId = HobbyId(7) }
                    ]
                },
                new()
                {
                    FirstName = "Anna",
                    LastName = "Schmidt",
                    Email = "anna.schmidt@example.com",
                    Phone = "+49 89 9876 5432",
                    CountryId = CountryId(3),
                    ProfessionId = ProfessionId(1),
                    PersonHobbies =
                    [
                        new PersonHobby { HobbyId = HobbyId(2) },
                        new PersonHobby { HobbyId = HobbyId(6) }
                    ]
                }
            };

            foreach (var person in persons)
            {
                person.UserId = defaultUser.Id;
            }

            await db.Persons.AddRangeAsync(persons, ct);
            await db.SaveChangesAsync(ct);
        }
        else
        {
            var orphanPersons = await db.Persons
                .Where(p => p.UserId == null)
                .ToListAsync(ct);

            if (orphanPersons.Count > 0)
            {
                foreach (var person in orphanPersons)
                {
                    person.UserId = defaultUser.Id;
                }

                await db.SaveChangesAsync(ct);
            }
        }
    }
}

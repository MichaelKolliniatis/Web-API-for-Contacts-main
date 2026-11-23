using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using Web_API_for_Contacts_2._0.Dtos;
using Web_API_for_Contacts_2._0.Models;

namespace Web_API_for_Contacts_2._0.Data.Repositories
{
    public class PersonRepository : GenericRepository<Person>, IPersonRepository
    {
        private readonly ContactsDbContext _ctx;

        public PersonRepository(ContactsDbContext context) : base(context)
        {
            _ctx = context;
        }

        public async Task<PagedResult<PersonDto>> GetFilteredProjectedAsync(
            int userId,
            int? countryId,
            int? professionId,
            int? hobbyId,
            string? searchTerm,
            string? sortBy,
            bool sortDescending,
            int pageNumber,
            int pageSize,
            AutoMapper.IConfigurationProvider mapperConfig,
            CancellationToken ct = default)
        {
            IQueryable<Person> query = _ctx.Persons
                .AsNoTracking()
                .Where(p => p.UserId == userId);

            if (countryId.HasValue)
                query = query.Where(p => p.CountryId == countryId.Value);

            if (professionId.HasValue)
                query = query.Where(p => p.ProfessionId == professionId.Value);

            if (hobbyId.HasValue)
                query = query.Where(p => p.PersonHobbies.Any(ph => ph.HobbyId == hobbyId.Value));

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = searchTerm.Trim();
                query = query.Where(p =>
                    p.FirstName.Contains(term) ||
                    p.LastName.Contains(term) ||
                    (p.Email != null && p.Email.Contains(term)));
            }

            var totalCount = await query.CountAsync(ct);

            query = (sortBy?.Trim().ToLowerInvariant()) switch
            {
                "firstname" => sortDescending
                    ? query.OrderByDescending(p => p.FirstName).ThenBy(p => p.Id)
                    : query.OrderBy(p => p.FirstName).ThenBy(p => p.Id),
                "lastname" => sortDescending
                    ? query.OrderByDescending(p => p.LastName).ThenBy(p => p.Id)
                    : query.OrderBy(p => p.LastName).ThenBy(p => p.Id),
                "email" => sortDescending
                    ? query.OrderByDescending(p => p.Email).ThenBy(p => p.Id)
                    : query.OrderBy(p => p.Email).ThenBy(p => p.Id),
                _ => sortDescending
                    ? query.OrderByDescending(p => p.Id)
                    : query.OrderBy(p => p.Id)
            };

            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ProjectTo<PersonDto>(mapperConfig)
                .ToListAsync(ct);

            return new PagedResult<PersonDto>
            {
                Items = items,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = totalCount
            };
        }

        public async Task<PersonDto?> GetProjectedByIdAsync(
            int id,
            int userId,
            AutoMapper.IConfigurationProvider mapperConfig,
            CancellationToken ct = default)
        {
            return await _ctx.Persons
                .AsNoTracking()
                .Where(p => p.Id == id && p.UserId == userId)
                .ProjectTo<PersonDto>(mapperConfig)
                .FirstOrDefaultAsync(ct);
        }

        public async Task<Person?> GetByIdForUserAsync(
            int id,
            int userId,
            bool asNoTracking = false,
            CancellationToken ct = default)
        {
            IQueryable<Person> query = _ctx.Persons;
            if (asNoTracking)
                query = query.AsNoTracking();

            return await query.FirstOrDefaultAsync(p => p.Id == id && p.UserId == userId, ct);
        }

    }
}
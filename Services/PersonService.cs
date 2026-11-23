using AutoMapper;
using Web_API_for_Contacts_2._0.Data.Repositories;
using Web_API_for_Contacts_2._0.Dtos;
using Web_API_for_Contacts_2._0.Models;

namespace Web_API_for_Contacts_2._0.Services;

public class PersonService(
    IPersonRepository personRepo,
    IGenericRepository<Country> countries,
    IGenericRepository<Profession> professions,
    IGenericRepository<Hobby> hobbies,
    IGenericRepository<PersonHobby> personHobbies,
    IUnitOfWork uow,
    IMapper mapper) : IPersonService
{
    private readonly IPersonRepository _personRepo = personRepo;
    private readonly IGenericRepository<Country> _countries = countries;
    private readonly IGenericRepository<Profession> _professions = professions;
    private readonly IGenericRepository<Hobby> _hobbies = hobbies;
    private readonly IGenericRepository<PersonHobby> _personHobbies = personHobbies;
    private readonly IUnitOfWork _uow = uow;
    private readonly IMapper _mapper = mapper;

    private const int MaxPageSize = 100;

    public async Task<PagedResult<PersonDto>> GetAllAsync(
        int userId,
        int? countryId,
        int? professionId,
        int? hobbyId,
        string? searchTerm = null,
        string? sortBy = null,
        bool sortDescending = false,
        int pageNumber = 1,
        int pageSize = 10,
        CancellationToken ct = default)
    {
        if (pageNumber < 1)
            pageNumber = 1;

        if (pageSize < 1)
            pageSize = 10;
        else if (pageSize > MaxPageSize)
            pageSize = MaxPageSize;

        return await _personRepo.GetFilteredProjectedAsync(
            userId,
            countryId,
            professionId,
            hobbyId,
            searchTerm,
            sortBy,
            sortDescending,
            pageNumber,
            pageSize,
            _mapper.ConfigurationProvider,
            ct);
    }

    public async Task<PersonDto?> GetByIdAsync(int id, int userId, CancellationToken ct = default)
    {
        return await _personRepo.GetProjectedByIdAsync(
            id,
            userId,
            _mapper.ConfigurationProvider,
            ct);
    }

    public async Task<(PersonDto? Person, List<string> Errors)> CreateAsync(int userId, CreateUpdatePersonDto input, CancellationToken ct = default)
    {
        var validationErrors = await ValidateReferencesAsync(input, ct);
        if (validationErrors.Count > 0)
            return (null, validationErrors);

        var person = new Person
        {
            FirstName = input.FirstName,
            LastName = input.LastName,
            Email = input.Email,
            Phone = input.Phone,
            CountryId = input.CountryId,
            ProfessionId = input.ProfessionId,
            UserId = userId,
            PersonHobbies = input.HobbyIds?.Select(id => new PersonHobby { HobbyId = id }).ToList()
                            ?? new List<PersonHobby>()
        };

        await _personRepo.AddAsync(person, ct);
        await _uow.SaveChangesAsync(ct);

        var personDto = await _personRepo.GetProjectedByIdAsync(
            person.Id,
            userId,
            _mapper.ConfigurationProvider,
            ct);

        return (personDto, []);
    }

    public async Task<(PersonDto? Person, List<string> Errors)> UpdateAsync(int id, int userId, CreateUpdatePersonDto input, CancellationToken ct = default)
    {
        var person = await _personRepo.GetByIdForUserAsync(id, userId, asNoTracking: false, ct);
        if (person is null)
            return (null, []);

        var validationErrors = await ValidateReferencesAsync(input, ct);
        if (validationErrors.Count > 0)
            return (null, validationErrors);

        person.FirstName = input.FirstName;
        person.LastName = input.LastName;
        person.Email = input.Email;
        person.Phone = input.Phone;
        person.CountryId = input.CountryId;
        person.ProfessionId = input.ProfessionId;

        await _personHobbies.DeleteWhereAsync(ph => ph.PersonId == id, ct);

        if (input.HobbyIds is { Count: > 0 })
        {
            person.PersonHobbies = input.HobbyIds
                .Select(hobbyId => new PersonHobby
                {
                    PersonId = id,
                    HobbyId = hobbyId
                })
                .ToList();
        }
        else
        {
            person.PersonHobbies = new List<PersonHobby>();
        }

        await _personRepo.UpdateAsync(person, ct);
        await _uow.SaveChangesAsync(ct);

        var personDto = await _personRepo.GetProjectedByIdAsync(
            id,
            userId,
            _mapper.ConfigurationProvider,
            ct);

        return (personDto, []);
    }

    public async Task<bool> DeleteAsync(int id, int userId, CancellationToken ct = default)
    {
        var person = await _personRepo.GetByIdForUserAsync(id, userId, asNoTracking: false, ct);
        if (person is null)
            return false;

        await _personHobbies.DeleteWhereAsync(ph => ph.PersonId == id, ct);
        await _personRepo.DeleteAsync(person, ct);
        await _uow.SaveChangesAsync(ct);

        return true;
    }

    private async Task<List<string>> ValidateReferencesAsync(CreateUpdatePersonDto input, CancellationToken ct)
    {
        var validationErrors = new List<string>();

        if (input.CountryId.HasValue)
        {
            var countryExists = await _countries.ExistsAsync(c => c.Id == input.CountryId.Value, ct);
            if (!countryExists)
                validationErrors.Add($"No country found with ID = {input.CountryId}");
        }

        if (input.ProfessionId.HasValue)
        {
            var professionExists = await _professions.ExistsAsync(p => p.Id == input.ProfessionId.Value, ct);
            if (!professionExists)
                validationErrors.Add($"No profession found with ID = {input.ProfessionId}");
        }

        if (input.HobbyIds is { Count: > 0 })
        {
            var ids = input.HobbyIds;

            var existingHobbyIds = await _hobbies.SelectWhereAsync(
                h => ids.Contains(h.Id),
                h => h.Id,
                asNoTracking: true,
                ct: ct);

            var invalidHobbyIds = ids.Except(existingHobbyIds).ToList();
            if (invalidHobbyIds.Count > 0)
                validationErrors.Add($"No hobbies found with IDs = {string.Join(", ", invalidHobbyIds)}");
        }

        return validationErrors;
    }
}

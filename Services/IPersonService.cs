using Web_API_for_Contacts_2._0.Dtos;

namespace Web_API_for_Contacts_2._0.Services;

public interface IPersonService
{
    Task<PagedResult<PersonDto>> GetAllAsync(
        int userId,
        int? countryId,
        int? professionId,
        int? hobbyId,
        string? searchTerm = null,
        string? sortBy = null,
        bool sortDescending = false,
        int pageNumber = 1,
        int pageSize = 10,
        CancellationToken ct = default);
    Task<PersonDto?> GetByIdAsync(int id, int userId, CancellationToken ct = default);
    Task<(PersonDto? Person, List<string> Errors)> CreateAsync(int userId, CreateUpdatePersonDto input, CancellationToken ct = default);
    Task<(PersonDto? Person, List<string> Errors)> UpdateAsync(int id, int userId, CreateUpdatePersonDto input, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, int userId, CancellationToken ct = default);
}

using AutoMapper;
using Web_API_for_Contacts_2._0.Dtos;
using Web_API_for_Contacts_2._0.Models;

namespace Web_API_for_Contacts_2._0.Data.Repositories
{
    public interface IPersonRepository : IGenericRepository<Person>
    {
        Task<PagedResult<PersonDto>> GetFilteredProjectedAsync(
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
            CancellationToken ct = default);

        Task<PersonDto?> GetProjectedByIdAsync(
            int id,
            int userId,
            AutoMapper.IConfigurationProvider mapperConfig,
            CancellationToken ct = default);

        Task<Person?> GetByIdForUserAsync(
            int id,
            int userId,
            bool asNoTracking = false,
            CancellationToken ct = default);

    }
}
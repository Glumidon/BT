using Microsoft.EntityFrameworkCore;
using BloomTalent.Catalogs.Application.Specializations.Services;
using BloomTalent.Catalogs.Application.Specializations.Queries;

namespace BloomTalent.Catalogs.Infrastructure.Persistence.Services;

/// <summary>
/// Implementation of the <see cref="ICatalogsQueryService"/> using the EF Core Read DbContext.
/// This class resides in the Infrastructure layer, implementing the Application's contract.
/// </summary>
public class CatalogsQueryService : ICatalogsQueryService
{
    private readonly CatalogsReadContext _readContext;

    public CatalogsQueryService(CatalogsReadContext readContext)
    {
        _readContext = readContext;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<SpecializationDto>> GetAllSpecializationsAsync(CancellationToken cancellationToken = default)
    {
        // Optimized projection and no tracking directly from the DbContext
        var specializations = await _readContext.Specializations
            .AsNoTracking()
            .Include(s => s.Technologies)
            .Select(s => new SpecializationDto(
                s.Id,
                s.Name,
                s.Technologies.Select(t => new TechnologyDto(t.Id, t.Name)).ToList()
            ))
            .ToListAsync(cancellationToken);

        return specializations;
    }

    /// <inheritdoc />
    public Task<TechnologyDto?> GetTechnologyByIdAsync(Guid technologyId, CancellationToken cancellationToken = default)
    {
        return Task.FromResult<TechnologyDto?>(null);
    }
}
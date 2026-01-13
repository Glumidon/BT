using BloomTalent.Catalogs.Application.Specializations.Services;
using BloomTalent.Shared.Kernel.CQRS;
using BloomTalent.Shared.Kernel.Results;

namespace BloomTalent.Catalogs.Application.Specializations.Queries.GetAllSpecializations;

/// <summary>
/// Handles the query to retrieve all specializations and maps them to DTOs.
/// </summary>
public class GetAllSpecializationsQueryHandler : IQueryHandler<GetAllSpecializationsQuery, IEnumerable<SpecializationDto>>
{
    private readonly ICatalogsQueryService _queryService;

    /// <summary>
    /// Initializes a new instance of the <see cref="GetAllSpecializationsQueryHandler"/> class.
    /// </summary>
    /// <param name="queryService">The application-defined service contract for reading catalogs.</param>
    public GetAllSpecializationsQueryHandler(ICatalogsQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public async Task<Result<IEnumerable<SpecializationDto>>> HandleAsync(
        GetAllSpecializationsQuery query,
        CancellationToken cancellationToken = default)
    {
        IReadOnlyList<SpecializationDto> specializations = await _queryService.GetAllSpecializationsAsync(cancellationToken);

        // We use the Result<T> pattern, implicitly converting the list to a successful Result
        return specializations.ToList();
    }
}
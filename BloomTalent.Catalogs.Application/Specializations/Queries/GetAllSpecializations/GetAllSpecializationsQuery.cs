using BloomTalent.Shared.Kernel.CQRS;

namespace BloomTalent.Catalogs.Application.Specializations.Queries.GetAllSpecializations;

/// <summary>
/// Query to retrieve all specializations and their technologies for global referencing.
/// </summary>
public record GetAllSpecializationsQuery() : IQuery<IReadOnlyList<SpecializationDto>>;
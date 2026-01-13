namespace BloomTalent.Catalogs.Application.Specializations.Queries;

/// <summary>
/// Data Transfer Object for a specialization, including its associated technologies.
/// </summary>
public record SpecializationDto(Guid Id, string Name, IReadOnlyList<TechnologyDto> Technologies);
using GenericReportGenerator.Infrastructure.Common.Exceptions;

namespace GenericReportGenerator.Infrastructure.Features.Cities.Exceptions;

public class CityNotFoundException(long cityId) : NotFoundException(
    $"City with id '{cityId}' not found.");

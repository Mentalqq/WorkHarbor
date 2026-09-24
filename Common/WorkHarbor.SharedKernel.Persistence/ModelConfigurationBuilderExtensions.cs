using Microsoft.EntityFrameworkCore;

namespace WorkHarbor.SharedKernel.Persistence;

public static class ModelConfigurationBuilderExtensions
{
    public static void UseUtcDateTimes(this ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>();
    }
}

namespace WorkHarbor.SharedKernel.Persistence;

public static class SoftDeleteFilter
{
    public const string Sql = "deleted_at IS NULL";
}

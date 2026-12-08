namespace Relora.Shared.Infrastructure.Media;

public sealed class MediaOptions
{
    public const string SectionName = "R2";

    public string BuildKey(Guid ownerId, Guid fileId, string extension)
    {
        return $"lots/{ownerId:N}/{fileId:N}{extension}";
    }
    public string BucketName { get; set; } = default!;
    public string PublicBaseUrl { get; set; } = default!;
    public string AccessKeyId { get; set; } = default!;
    public string SecretAccessKey { get; set; } = default!;
    public string AccountId { get; set; } = default!;
    public string ServiceUrl { get; set; } = default!;
}

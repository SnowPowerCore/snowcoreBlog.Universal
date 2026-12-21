using System.Runtime.Serialization;
using MemoryPack;
using MessagePack;

namespace snowcoreBlog.PublicApi.BusinessObjects.Dto;

/// <summary>
/// Real-time author display name availability result returned by the
/// <see cref="Services.IAuthorDisplayNameAvailabilityService"/> Fusion compute service.
/// </summary>
/// <param name="Status">Coarse availability status (idle/checking/available/taken/invalid).</param>
/// <param name="CheckedAt">UTC timestamp the underlying check was performed; null while pending.</param>
[DataContract, MemoryPackable]
public sealed partial record AuthorDisplayNameAvailability(
    [property: DataMember(Order = 0), Key(0)] AuthorDisplayNameAvailabilityStatus Status,
    [property: DataMember(Order = 1), Key(1)] DateTimeOffset? CheckedAt = null)
{
    public static readonly AuthorDisplayNameAvailability Idle =
        new(AuthorDisplayNameAvailabilityStatus.Idle);

    public static AuthorDisplayNameAvailability Checking() =>
        new(AuthorDisplayNameAvailabilityStatus.Checking);

    public static AuthorDisplayNameAvailability Available(DateTimeOffset at) =>
        new(AuthorDisplayNameAvailabilityStatus.Available, at);

    public static AuthorDisplayNameAvailability Taken(DateTimeOffset at) =>
        new(AuthorDisplayNameAvailabilityStatus.Taken, at);
}

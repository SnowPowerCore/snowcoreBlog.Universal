namespace snowcoreBlog.PublicApi.Constants;

/// <summary>
/// Shared rules of the profile-editing feature (readers, authors and admins).
/// The cooldown is a rolling window: a nickname/display-name change is allowed
/// again once <see cref="NickNameCooldownDays"/> have passed since the last one.
/// Admin-initiated edits bypass the cooldown.
/// </summary>
public static class ProfileEditConstants
{
    /// <summary>One nickname/display-name change per rolling 30-day window.</summary>
    public const int NickNameCooldownDays = 30;
}

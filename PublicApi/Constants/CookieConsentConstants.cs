namespace snowcoreBlog.PublicApi.Constants;

public sealed class CookieConsentConstants
{
    /// <summary>
    /// Version of the cookie policy the consent dialog currently presents.
    /// Bump it whenever the set of categories or their descriptions changes —
    /// every stored consent referencing an older version is re-asked.
    /// </summary>
    public const int CurrentPolicyVersion = 1;

    /// <summary>
    /// Browser cookie carrying the pseudonymous consent identifier. It stores
    /// the consent decision ONLY (never identity or analytics data) and is
    /// therefore treated as strictly necessary.
    /// </summary>
    public const string CookieName = "snowcore-blog-cookie-consent";

    /// <summary>
    /// Consent cookie lifetime in days; the backend retention job removes
    /// stored records that have not been refreshed within this window.
    /// </summary>
    public const int CookieMaxAgeDays = 365;
}
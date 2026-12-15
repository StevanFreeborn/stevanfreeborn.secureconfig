namespace StevanFreeborn.Extensions.Configuration.Secure.Cli.Configuration;

internal static class SecureConfigProfileResolver
{
  public static SecureConfigProfile Resolve(SecureConfigCliOptions options, string? profileName)
  {
    ArgumentNullException.ThrowIfNull(options);

    var resolvedProfileName = string.IsNullOrWhiteSpace(profileName)
      ? options.DefaultProfile
      : profileName;

    if (options.Profiles.TryGetValue(resolvedProfileName, out var profile) is false)
    {
      throw new InvalidOperationException($"Secure configuration profile '{resolvedProfileName}' not found.");
    }

    return profile;
  }
}
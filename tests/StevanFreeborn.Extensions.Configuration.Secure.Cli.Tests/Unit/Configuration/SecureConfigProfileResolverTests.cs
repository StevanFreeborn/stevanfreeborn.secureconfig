using StevanFreeborn.Extensions.Configuration.Secure.Cli.Configuration;

namespace StevanFreeborn.Extensions.Configuration.Secure.Cli.Tests.Unit.Configuration;

public class SecureConfigProfileResolverTests
{
  [Fact]
  public void Resolve_WhenProfileExists_ItShouldReturnProfile()
  {
    var expectedProfile = new SecureConfigProfile();
    var options = new SecureConfigCliOptions
    {
      DefaultProfile = "Default",
      Profiles = new Dictionary<string, SecureConfigProfile>(StringComparer.OrdinalIgnoreCase)
      {
        ["Default"] = expectedProfile,
      },
    };

    var result = SecureConfigProfileResolver.Resolve(options, "Default");

    result.Should().BeSameAs(expectedProfile);
  }

  [Fact]
  public void Resolve_WhenProfileNameIsNull_ItShouldUseDefaultProfile()
  {
    var expectedProfile = new SecureConfigProfile();
    var options = new SecureConfigCliOptions
    {
      DefaultProfile = "Default",
      Profiles = new Dictionary<string, SecureConfigProfile>(StringComparer.OrdinalIgnoreCase)
      {
        ["Default"] = expectedProfile,
      },
    };

    var result = SecureConfigProfileResolver.Resolve(options, null);

    result.Should().BeSameAs(expectedProfile);
  }

  [Fact]
  public void Resolve_WhenProfileDoesNotExist_ItShouldThrowInvalidOperationException()
  {
    var options = new SecureConfigCliOptions
    {
      DefaultProfile = "Default",
      Profiles = new Dictionary<string, SecureConfigProfile>(StringComparer.OrdinalIgnoreCase),
    };

    var act = () => SecureConfigProfileResolver.Resolve(options, "Missing");

    act.Should().Throw<InvalidOperationException>()
      .WithMessage("Secure configuration profile 'Missing' not found.");
  }
}
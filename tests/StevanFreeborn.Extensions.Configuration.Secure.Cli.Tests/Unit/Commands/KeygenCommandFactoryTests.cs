using StevanFreeborn.Extensions.Configuration.Secure.Cli.Commands;

namespace StevanFreeborn.Extensions.Configuration.Secure.Cli.Tests.Unit.Commands;

public class KeygenCommandFactoryTests
{
  [Fact]
  public void Constructor_WhenCalledWithNullTerminal_ItShouldThrowArgumentNullException()
  {
    var act = () => new KeygenCommandFactory(null!);
    act.Should().Throw<ArgumentNullException>();
  }

  [Fact]
  public void Create_WhenCalled_ItShouldReturnCommand()
  {
    var factory = new KeygenCommandFactory(new MockTerminal());
    var command = factory.Create();
    command.Name.Should().Be("keygen");
  }
}
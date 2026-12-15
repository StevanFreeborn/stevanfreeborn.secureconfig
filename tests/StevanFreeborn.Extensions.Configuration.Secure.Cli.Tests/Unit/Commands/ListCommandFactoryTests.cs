using Moq;

using StevanFreeborn.Extensions.Configuration.Secure.Cli.Commands;
using StevanFreeborn.Extensions.Configuration.Secure.Storage;

namespace StevanFreeborn.Extensions.Configuration.Secure.Cli.Tests.Unit.Commands;

public class ListCommandFactoryTests
{
  [Fact]
  public void Constructor_WhenCalledWithNullStorageProvider_ItShouldThrowArgumentNullException()
  {
    var act = () => new ListCommandFactory(null!, new MockTerminal());
    act.Should().Throw<ArgumentNullException>();
  }

  [Fact]
  public void Constructor_WhenCalledWithNullTerminal_ItShouldThrowArgumentNullException()
  {
    var act = () => new ListCommandFactory(Mock.Of<ISecureStorageProvider>(), null!);
    act.Should().Throw<ArgumentNullException>();
  }

  [Fact]
  public void Create_WhenCalled_ItShouldReturnCommand()
  {
    var factory = new ListCommandFactory(Mock.Of<ISecureStorageProvider>(), new MockTerminal());
    var command = factory.Create();
    command.Name.Should().Be("list");
  }
}
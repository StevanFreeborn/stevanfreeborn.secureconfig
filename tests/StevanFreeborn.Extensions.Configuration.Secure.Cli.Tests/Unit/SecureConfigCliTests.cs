using System.CommandLine;

using Microsoft.Extensions.Hosting;

using Moq;

using StevanFreeborn.Extensions.Configuration.Secure.Cli.Commands;

namespace StevanFreeborn.Extensions.Configuration.Secure.Cli.Tests.Unit;

public class SecureConfigCliTests
{
  private readonly Mock<IHostApplicationLifetime> _mockLifetime = new();
  private readonly Mock<ICommandFactory> _mockCommandFactory = new();

  public SecureConfigCliTests()
  {
    _mockCommandFactory.Setup(m => m.Create()).Returns(new Command("test-command"));
  }

  [Fact]
  public void Constructor_WhenCalled_ItShouldCallCreateOnAllFactoriesPassedIn()
  {
    _ = new SecureConfigCli([], _mockLifetime.Object, [_mockCommandFactory.Object]);
    _mockCommandFactory.Verify(static m => m.Create(), Times.Once());
  }

  [Fact]
  public async Task StartAsync_WhenCalledWithHelpFlag_ItShouldRunTheCLI()
  {
    // Arrange
    var sut = new SecureConfigCli(["--help"], _mockLifetime.Object, [_mockCommandFactory.Object]);

    // Act
    await sut.StartAsync(CancellationToken.None);

    // Assert
    _mockLifetime.Verify(m => m.StopApplication(), Times.Once());
  }

  [Fact]
  public async Task StartAsync_WhenCalledWithCommandArgs_ItShouldInvokeTheCommand()
  {
    // Arrange
    var wasCalled = false;
    var command = new Command("test-command");
    command.SetAction((_) => wasCalled = true);
    _mockCommandFactory.Setup(m => m.Create()).Returns(command);
    var sut = new SecureConfigCli(["test-command"], _mockLifetime.Object, [_mockCommandFactory.Object]);

    // Act
    await sut.StartAsync(CancellationToken.None);

    // Assert
    wasCalled.Should().BeTrue();
    _mockLifetime.Verify(m => m.StopApplication(), Times.Once());
  }

  [Fact]
  public async Task StopAsync_WhenCalled_ItShouldNotThrowException()
  {
    var sut = new SecureConfigCli([], _mockLifetime.Object, [_mockCommandFactory.Object]);
    var act = async () => await sut.StopAsync(CancellationToken.None);
    await act.Should().NotThrowAsync();
  }
}
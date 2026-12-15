using Moq;

using StevanFreeborn.Extensions.Configuration.Secure.Cli.Commands;
using StevanFreeborn.Extensions.Configuration.Secure.Storage;

namespace StevanFreeborn.Extensions.Configuration.Secure.Cli.Tests.Unit.Commands;

public class ListCommandTests
{
  private readonly Mock<ISecureStorageProvider> _mockStorage = new();
  private readonly MockTerminal _mockTerminal = new();
  private readonly ListCommandFactory _sut;

  public ListCommandTests()
  {
    _sut = new ListCommandFactory(_mockStorage.Object, _mockTerminal);
  }

  [Fact]
  public async Task Invoke_WhenNoKeysExist_ItShouldPrintNoKeysMessage()
  {
    _mockStorage
      .Setup(m => m.ReadAllAsync(It.IsAny<CancellationToken>()))
      .ReturnsAsync(new Dictionary<string, string>());

    var command = _sut.Create();
    var exitCode = await command.Parse([]).InvokeAsync();

    exitCode.Should().Be(ExitCodes.Success);
    _mockTerminal.Output.Should().Contain("No keys found.");
  }

  [Fact]
  public async Task Invoke_WhenKeysExist_ItShouldPrintSortedKeys()
  {
    _mockStorage
      .Setup(m => m.ReadAllAsync(It.IsAny<CancellationToken>()))
      .ReturnsAsync(new Dictionary<string, string>
      {
        ["zeta"] = "enc1",
        ["alpha"] = "enc2",
      });

    var command = _sut.Create();
    var exitCode = await command.Parse([]).InvokeAsync();

    exitCode.Should().Be(ExitCodes.Success);
    var lines = _mockTerminal.Output
      .Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
    lines.Should().Equal("alpha", "zeta");
  }
}
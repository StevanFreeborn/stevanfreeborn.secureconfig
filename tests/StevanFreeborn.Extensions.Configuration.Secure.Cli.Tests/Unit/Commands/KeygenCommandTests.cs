using StevanFreeborn.Extensions.Configuration.Secure.Cli.Commands;

namespace StevanFreeborn.Extensions.Configuration.Secure.Cli.Tests.Unit.Commands;

public class KeygenCommandTests
{
  private readonly MockTerminal _mockTerminal = new();
  private readonly KeygenCommandFactory _sut;

  public KeygenCommandTests()
  {
    _sut = new KeygenCommandFactory(_mockTerminal);
  }

  [Fact]
  public async Task Invoke_WhenCalled_ItShouldWriteBase64KeyOf32Bytes()
  {
    var command = _sut.Create();

    var exitCode = await command.Parse([]).InvokeAsync();

    exitCode.Should().Be(ExitCodes.Success);
    _mockTerminal.Output.Should().NotBeNullOrWhiteSpace();
    var keyBytes = Convert.FromBase64String(_mockTerminal.Output.Trim());
    keyBytes.Should().HaveCount(32);
  }

  [Fact]
  public async Task Invoke_WhenCalledMultipleTimes_ItShouldGenerateDifferentKeys()
  {
    var command = _sut.Create();
    var terminal2 = new MockTerminal();
    var sut2 = new KeygenCommandFactory(terminal2);

    await command.Parse([]).InvokeAsync();
    await sut2.Create().Parse([]).InvokeAsync();

    _mockTerminal.Output.Should().NotBe(terminal2.Output);
  }
}
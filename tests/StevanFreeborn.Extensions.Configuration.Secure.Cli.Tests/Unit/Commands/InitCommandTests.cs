using StevanFreeborn.Extensions.Configuration.Secure.Cli.Commands;

namespace StevanFreeborn.Extensions.Configuration.Secure.Cli.Tests.Unit.Commands;

public class InitCommandTests : IDisposable
{
  private readonly MockTerminal _mockTerminal = new();
  private readonly InitCommandFactory _sut;
  private readonly string _tempDir = Path.Combine(Path.GetTempPath(), "secureconfig-cli-tests", Guid.NewGuid().ToString("N"));

  public InitCommandTests()
  {
    Directory.CreateDirectory(_tempDir);
    _sut = new InitCommandFactory(_mockTerminal);
  }

  [Fact]
  public async Task Invoke_WhenNoOutputSpecified_ItShouldPrintTemplate()
  {
    var command = _sut.Create();

    var exitCode = await command.Parse([]).InvokeAsync();

    exitCode.Should().Be(ExitCodes.Success);
    _mockTerminal.Output.Should().Contain("\"DefaultProfile\"");
    _mockTerminal.Output.Should().Contain("\"Profiles\"");
    _mockTerminal.Output.Should().Contain("\"MachineId\"");
  }

  [Fact]
  public async Task Invoke_WhenOutputSpecified_ItShouldWriteTemplateFile()
  {
    var path = Path.Combine(_tempDir, "appsettings.json");
    var command = _sut.Create();

    var exitCode = await command.Parse(["--output", path]).InvokeAsync();

    exitCode.Should().Be(ExitCodes.Success);
    File.Exists(path).Should().BeTrue();
    var content = await File.ReadAllTextAsync(path);
    content.Should().Contain("\"DefaultProfile\"");
    _mockTerminal.Output.Should().Contain(path);
  }

  [Fact]
  public async Task Invoke_WhenOutputFileExists_ItShouldNotOverwriteAndReturnError()
  {
    var path = Path.Combine(_tempDir, "appsettings.json");
    await File.WriteAllTextAsync(path, "existing");
    var command = _sut.Create();

    var exitCode = await command.Parse(["--output", path]).InvokeAsync();

    exitCode.Should().Be(ExitCodes.FileAlreadyExists);
    (await File.ReadAllTextAsync(path)).Should().Be("existing");
    _mockTerminal.Output.Should().Contain("already exists");
  }

  [Fact]
  public async Task Invoke_WhenOutputFileExistsAndForceSpecified_ItShouldOverwrite()
  {
    var path = Path.Combine(_tempDir, "appsettings.json");
    await File.WriteAllTextAsync(path, "existing");
    var command = _sut.Create();

    var exitCode = await command.Parse(["--output", path, "--force"]).InvokeAsync();

    exitCode.Should().Be(ExitCodes.Success);
    var content = await File.ReadAllTextAsync(path);
    content.Should().Contain("\"DefaultProfile\"");
  }

  public void Dispose()
  {
    if (Directory.Exists(_tempDir))
    {
      Directory.Delete(_tempDir, recursive: true);
    }
  }
}
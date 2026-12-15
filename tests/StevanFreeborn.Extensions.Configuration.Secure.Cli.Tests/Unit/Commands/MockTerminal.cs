using StevanFreeborn.Extensions.Configuration.Secure.Cli.Commands;

namespace StevanFreeborn.Extensions.Configuration.Secure.Cli.Tests.Unit.Commands;

internal sealed class MockTerminal : ITerminal
{
  public string Output { get; private set; } = string.Empty;
  public void WriteLine(string value) => Output += value + Environment.NewLine;
}
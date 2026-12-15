using System.CommandLine;
using System.Security.Cryptography;

namespace StevanFreeborn.Extensions.Configuration.Secure.Cli.Commands;

internal sealed class KeygenCommandFactory(ITerminal terminal) : ICommandFactory
{
  private const string CommandName = "keygen";
  private const string CommandDescription = "Generates a new Base64-encoded 32-byte AES-256 encryption key";

  private readonly ITerminal _terminal = terminal ?? throw new ArgumentNullException(nameof(terminal));

  public Command Create()
  {
    var command = new Command(CommandName, CommandDescription);

    command.SetAction(Handle);

    return command;
  }

  private int Handle(ParseResult result)
  {
    var key = new byte[32];
    RandomNumberGenerator.Fill(key);

    _terminal.WriteLine(Convert.ToBase64String(key));

    return ExitCodes.Success;
  }
}
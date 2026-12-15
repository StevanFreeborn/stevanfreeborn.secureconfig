using System.CommandLine;

using StevanFreeborn.Extensions.Configuration.Secure.Storage;

namespace StevanFreeborn.Extensions.Configuration.Secure.Cli.Commands;

internal sealed class ListCommandFactory(
  ISecureStorageProvider storageProvider,
  ITerminal terminal
) : ICommandFactory
{
  private const string CommandName = "list";
  private const string CommandDescription = "Lists all stored configuration keys for the selected profile";

  private readonly ISecureStorageProvider _storageProvider = storageProvider ?? throw new ArgumentNullException(nameof(storageProvider));
  private readonly ITerminal _terminal = terminal ?? throw new ArgumentNullException(nameof(terminal));

  public Command Create()
  {
    var command = new Command(CommandName, CommandDescription);

    command.SetAction(HandleAsync);

    return command;
  }

  private async Task<int> HandleAsync(ParseResult result, CancellationToken ct)
  {
    var data = await _storageProvider.ReadAllAsync(ct).ConfigureAwait(false);

    if (data.Count == 0)
    {
      _terminal.WriteLine("No keys found.");
      return ExitCodes.Success;
    }

    foreach (var key in data.Keys.OrderBy(static k => k, StringComparer.OrdinalIgnoreCase))
    {
      _terminal.WriteLine(key);
    }

    return ExitCodes.Success;
  }
}
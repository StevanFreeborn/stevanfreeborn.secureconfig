using System.CommandLine;

namespace StevanFreeborn.Extensions.Configuration.Secure.Cli.Commands;

internal sealed class InitCommandFactory(ITerminal terminal) : ICommandFactory
{
  private const string CommandName = "init";
  private const string CommandDescription = "Creates a starter secure-config profile configuration";

  private const string Template = """
{
  "DefaultProfile": "Default",
  "Profiles": {
    "Default": {
      "Storage": {
        "Type": "Json",
        "Json": {
          "FileName": "secure_config.json"
        }
      },
      "Key": {
        "Type": "MachineId"
      },
      "Crypto": {
        "Type": "Aes"
      }
    },
    "Development": {
      "Storage": {
        "Type": "Json",
        "Json": {
          "FileName": "secure_config.json"
        }
      },
      "Key": {
        "Type": "Base64",
        "Base64": {
          "Key": "<replace-with-base64-32-byte-key>"
        }
      },
      "Crypto": {
        "Type": "Aes"
      }
    }
  }
}
""";

  private readonly Option<string?> _outputOption = new("--output", "-o")
  {
    Description = "Path to write the configuration template to. If omitted, the template is printed to stdout.",
  };

  private readonly Option<bool> _forceOption = new("--force")
  {
    Description = "Overwrite the output file if it already exists.",
  };

  private readonly ITerminal _terminal = terminal ?? throw new ArgumentNullException(nameof(terminal));

  public Command Create()
  {
    var command = new Command(CommandName, CommandDescription)
    {
      _outputOption,
      _forceOption,
    };

    command.SetAction(HandleAsync);

    return command;
  }

  private async Task<int> HandleAsync(ParseResult result, CancellationToken ct)
  {
    var outputPath = result.GetValue(_outputOption);
    var force = result.GetValue(_forceOption);

    if (string.IsNullOrWhiteSpace(outputPath))
    {
      _terminal.WriteLine(Template);
      return ExitCodes.Success;
    }

    var fullPath = Path.GetFullPath(outputPath);

    if (File.Exists(fullPath) && force is false)
    {
      _terminal.WriteLine($"File '{fullPath}' already exists. Use --force to overwrite.");
      return ExitCodes.FileAlreadyExists;
    }

    var directory = Path.GetDirectoryName(fullPath);

    if (string.IsNullOrWhiteSpace(directory) is false)
    {
      Directory.CreateDirectory(directory);
    }

    await File.WriteAllTextAsync(fullPath, Template + Environment.NewLine, ct).ConfigureAwait(false);

    _terminal.WriteLine($"Created configuration template at '{fullPath}'.");

    return ExitCodes.Success;
  }
}
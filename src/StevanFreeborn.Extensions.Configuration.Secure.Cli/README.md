# StevanFreeborn.Extensions.Configuration.Secure.Cli

`secure-config` is a command-line utility for managing encrypted configuration values used by [StevanFreeborn.Extensions.Configuration.Secure](https://github.com/StevanFreeborn/stevanfreeborn.secureconfig).

## Installation

### .NET global tool

```bash
dotnet tool install --global StevanFreeborn.Extensions.Configuration.Secure.Cli
```

### Standalone binaries (Native AOT)

Download the platform binary from the [GitHub Releases](https://github.com/StevanFreeborn/stevanfreeborn.secureconfig/releases) page:

- `secure-config-win-x64.zip`
- `secure-config-win-arm64.zip`
- `secure-config-linux-x64.zip`
- `secure-config-linux-arm64.zip`
- `secure-config-osx-x64.zip`
- `secure-config-osx-arm64.zip`

## Configuration

The CLI uses an `appsettings.json` file to define profiles. Each profile specifies how secure configuration is stored and encrypted.

Create a starter config with:

```bash
secure-config init --output appsettings.json
```

### Example `appsettings.json`

```json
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
```

> The Base64 key must decode to exactly 32 bytes (AES-256). Generate one with `secure-config keygen`.
> Do not commit real production keys to source control.

## Usage

### Global options

- `--profile <name>`: Selects the profile to use. If omitted, `DefaultProfile` from config is used.

### Commands

#### `set`

Sets the value for the given key.

```bash
secure-config set "MySecretKey" "MySecretValue"
```

#### `get`

Retrieves the value for the given key.

```bash
secure-config get "MySecretKey"
```

Options:

- `--pretty`, `-p`: Pretty-print JSON values.

#### `delete`

Deletes the value for the given key.

```bash
secure-config delete "MySecretKey"
```

#### `list`

Lists stored keys for the selected profile.

```bash
secure-config list
```

#### `keygen`

Generates a new Base64-encoded 32-byte AES-256 key.

```bash
secure-config keygen
```

#### `init`

Prints a starter configuration template, or writes it to a file.

```bash
secure-config init
secure-config init --output appsettings.json
secure-config init --output appsettings.json --force
```

## Notes

- Storage paths in profiles are relative to the configured directory.
- The `MachineId` key provider binds encrypted values to the current machine and is not portable.
- The CLI manages values stored by `StevanFreeborn.Extensions.Configuration.Secure` using the same provider model.

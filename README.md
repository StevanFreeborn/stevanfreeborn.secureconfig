# StevanFreeborn.SecureConfig

A suite of .NET tools and libraries for managing encrypted configuration. This repository provides a secure configuration provider that extends `Microsoft.Extensions.Configuration`, enabling applications to store and retrieve sensitive settings safely using AES-256 encryption.

## Repository Overview

This repository is organized into three components, each with its own documentation:

### [Core Library](./src/StevanFreeborn.Extensions.Configuration.Secure/README.md)

**`StevanFreeborn.Extensions.Configuration.Secure`**

The library for .NET applications. It provides the `ISecureConfig` service and a custom `IConfigurationSource` for seamless integration with the standard .NET configuration system and Dependency Injection.

### [CLI Utility](./src/StevanFreeborn.Extensions.Configuration.Secure.Cli/README.md)

**`secure-config`**

A command-line tool used to manage the encrypted values consumed by the library. It allows developers and administrators to `set`, `get`, `list`, `delete`, `init`, and `keygen` encrypted configuration entries across different environments using profiles. Distributed as a .NET global tool and as Native AOT binaries on GitHub Releases.

### [Sample Application](./src/StevanFreeborn.Extensions.Configuration.Secure.Sample/README.md)

**`StevanFreeborn.Extensions.Configuration.Secure.Sample`**

A console application demonstrating various integration patterns, including machine-locked keys, custom storage providers, `IOptions` integration, and Native AOT support.

## Key Features

- **End-to-End Encryption:** Automatically encrypts values before storage and decrypts them on retrieval using AES-256 (GCM).
- **Machine-Bound Security:** Optionally derive encryption keys from unique hardware identifiers to prevent configuration portability.
- **Flexible Storage:** Includes a built-in JSON file provider with support for custom implementations.
- **Cloud-Native & Native AOT:** Fully compatible with Native AOT compilation via source-generated JSON metadata.
- **Standard .NET Integration:** Works out-of-the-box with `IConfiguration`, `IServiceCollection`, and the Options pattern.

## Getting Started

### Installation

Library (NuGet):

```bash
dotnet add package StevanFreeborn.Extensions.Configuration.Secure
```

CLI (.NET global tool):

```bash
dotnet tool install --global StevanFreeborn.Extensions.Configuration.Secure.Cli
```

CLI standalone binaries are also available on [GitHub Releases](https://github.com/StevanFreeborn/stevanfreeborn.secureconfig/releases).

### High-Level Workflow

1. **Configure:** Use the [Core Library](./src/StevanFreeborn.Extensions.Configuration.Secure/README.md) to add secure configuration to your app.
2. **Manage:** Use the [CLI Utility](./src/StevanFreeborn.Extensions.Configuration.Secure.Cli/README.md) to encrypt your secrets and save them to your storage (e.g., `secure_config.json`).
3. **Consume:** Access your secrets in code via `IConfiguration["MySecret"]` or by injecting `ISecureConfig`.

## Support Matrix

| Framework         | Support |
| :---------------- | :-----: |
| .NET 11.0+        |   ✅    |
| .NET 10.0+        |   ✅    |
| .NET 8.0+         |   ✅    |
| .NET Standard 2.1 |   ✅    |
| Native AOT        |   ✅    |

## License

This project is licensed under the [MIT License](./LICENSE.md).

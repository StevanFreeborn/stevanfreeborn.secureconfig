# Secure Configuration Sample Application

This sample application demonstrates the various features and integration patterns of the `StevanFreeborn.Extensions.Configuration.Secure` library. It covers everything from basic usage to advanced custom providers and Native AOT support.

## Overview

The sample is a console application that executes several "demos," each highlighting a specific aspect of the library:

1. **Basic File Storage**: Simple set/get operations using a Base64 encryption key and JSON file storage.
2. **Machine-Locked Keys**: Using the machine's unique ID to derive an encryption key, ensuring data can only be decrypted on the same machine.
3. **Host & Options Integration**: Integration with `Microsoft.Extensions.Hosting` and the standard .NET Options pattern (`IOptions`, `IOptionsSnapshot`, `IOptionsMonitor`).
4. **Configuration Provider Pattern**: Using the library as a standard `IConfiguration` source without Dependency Injection.
5. **Custom Storage Provider**: Implementing and using a custom `ISecureStorageProvider` (In-Memory in this example).
6. **Custom Key Provider**: Implementing and using a custom `IEncryptionKeyProvider` (Environment Variable based).
7. **Native AOT Support**: Using typed overloads with `JsonTypeInfo<T>` to support Native AOT compilation.

## Prerequisites

- [.NET 10.0 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) or later.

## How to Run

1. Navigate to the sample project directory:

   ```bash
   cd src/StevanFreeborn.Extensions.Configuration.Secure.Sample
   ```

2. Run the application:

   ```bash
   dotnet run
   ```

## Key Demos Explained

### Basic Usage

Demonstrates the fluent builder API to configure secure storage. It shows how to store and retrieve complex objects like `DatabaseSettings` and `SmtpSettings`.

```csharp
services.AddSecureConfig(builder =>
{
  builder
    .WithBase64EncryptionKey(myKey)
    .WithAesCryptoProvider()
    .UseJsonFileStorage(new JsonStorageOptions
    {
      DirectoryPath = "./config",
      FileName = "secure.json"
    });
});
```

### Machine-Locked Configuration

Shows how to use `WithMachineIdKey()` to bind the encrypted data to the hardware. This is useful for desktop applications or services where configuration shouldn't be portable between servers.

### Options Pattern Integration

Shows how the library integrates seamlessly with the .NET configuration system. By adding the secure configuration to `IConfigurationBuilder`, you can bind secure settings to `IOptions<T>` and benefit from features like `IOptionsMonitor` for real-time updates.

### Custom Providers

The library is highly extensible. The sample includes implementations for:

- `InMemoryStorageProvider`: Demonstrates how to store encrypted data in something other than a file (e.g., a database or cloud vault).
- `EnvironmentVariableKeyProvider`: Demonstrates how to fetch the encryption key from a secure source like an environment variable.

### Native AOT Support

For high-performance or cloud-native scenarios, the library supports Native AOT. The sample demonstrates using `AddJsonAotContext` and the `GetAsync`/`SetAsync` overloads that accept `JsonTypeInfo<T>`.

```csharp
await secureConfig.SetAsync("Database", dbSettings, AppJsonContext.Default.DatabaseSettings);
var db = await secureConfig.GetAsync("Database", AppJsonContext.Default.DatabaseSettings);
```

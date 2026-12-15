# StevanFreeborn.Extensions.Configuration.Secure

A secure configuration provider for .NET applications that provides encrypted storage and retrieval of configuration values. This library extends `Microsoft.Extensions.Configuration` to allow storing and retrieving sensitive settings securely, utilizing AES-GCM encryption with various key provider options including machine-bound keys, static base64 keys, and custom implementations. It fully supports Dependency Injection (DI) and Native AOT.

## Features

- Automatically encrypts values before writing to storage and decrypts upon retrieval.
- Built-in JSON file storage, with support for custom `ISecureStorageProvider` implementations.
- Flexible Key Management
  - Machine ID Key => Cryptographically derives an encryption key from the machine's unique identifier, binding the encrypted data to the specific machine.
  - Static Base64 Key => Supply your own static 32-byte Base64 key.
  - Custom Providers => Implement `IEncryptionKeyProvider` for custom key retrieval.
- Uses authenticated AES-GCM encryption via the default `AesCryptoProvider`.
- Provides overloads accepting `JsonTypeInfo<T>` to avoid runtime reflection.
- Seamlessly integrates with `IServiceCollection` and `IConfigurationBuilder`.

## Installation

Add the package to your project via the .NET CLI:

```bash
dotnet add package StevanFreeborn.Extensions.Configuration.Secure
```

## Getting Started

### Adding to ConfigurationBuilder

You can use the secure configuration provider as a standard configuration source:

```csharp
using StevanFreeborn.Extensions.Configuration.Secure;
using StevanFreeborn.Extensions.Configuration.Secure.Storage;

var builder = new ConfigurationBuilder();

builder.AddSecureConfig(secure =>
{
  secure.UseJsonFileStorage(new JsonStorageOptions
  {
    FileName = "securesettings.json",
    DirectoryPath = AppContext.BaseDirectory
  })
  .WithMachineIdKey()
  .WithAesCryptoProvider();
});

var config = builder.Build();

// Retrieve a previously stored secure value
var mySecret = config["MySecretKey"];
```

### Registering with Dependency Injection

To use the `ISecureConfig` service for dynamic storage, retrieval, and deletion of secure values during runtime, register it with the `IServiceCollection`:

```csharp
using StevanFreeborn.Extensions.Configuration.Secure;
using StevanFreeborn.Extensions.Configuration.Secure.Storage;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSecureConfig(secure =>
{
  secure.UseJsonFileStorage(options =>
    {
        options.FileName = "securesettings.json";
    })
    .WithMachineIdKey()
    .WithAesCryptoProvider();
});

var app = builder.Build();
```

## Usage: ISecureConfig Interface

Once registered in DI, you can inject `ISecureConfig` into your services to manage secure values asynchronously.

```csharp
public class MySecureService
{
  private readonly ISecureConfig _secureConfig;

  public MySecureService(ISecureConfig secureConfig)
  {
      _secureConfig = secureConfig;
  }

  public async Task ManageSecretsAsync()
  {
    // Store a secure value
    var secretData = new MySecretData { ApiKey = "12345-ABCDE" };
    await _secureConfig.SetAsync("MySecretData", secretData);

    // Retrieve a secure value
    var retrievedData = await _secureConfig.GetAsync<MySecretData>("MySecretData");

    // Delete a secure value
    bool deleted = await _secureConfig.DeleteAsync("MySecretData");
  }
}
```

## Native AOT Support

If you are building Native AOT applications, reflection-based JSON serialization is not supported. The library provides overloads that accept `JsonTypeInfo<T>` from a source-generated `JsonSerializerContext`.

### Create a JsonSerializerContext

```csharp
using System.Text.Json.Serialization;

[JsonSerializable(typeof(MySecretData))]
internal partial class MySecureJsonContext : JsonSerializerContext
{
}
```

### Configure the AOT Context

When setting up your secure configuration, register your JSON AOT context:

```csharp
builder.Services.AddSecureConfig(secure =>
{
  secure.UseJsonFileStorage(new JsonStorageOptions { FilePath = "secure.json" })
    .WithMachineIdKey()
    .WithAesCryptoProvider()
    .AddJsonAotContext(MySecureJsonContext.Default); // Register AOT context
});
```

### Use AOT Overloads

Pass the generated `JsonTypeInfo<T>` when calling `SetAsync` and `GetAsync`:

```csharp
await _secureConfig.SetAsync(
  "MySecretData",
  new MySecretData { ApiKey = "AOT-KEY" },
  MySecureJsonContext.Default.MySecretData
);

var data = await _secureConfig.GetAsync(
  "MySecretData",
  MySecureJsonContext.Default.MySecretData
);
```

## Custom Providers

The library is designed to be extensible. You can substitute the default implementations with your own.

- Custom Storage => Implement `ISecureStorageProvider` and register it using `secure.UseCustomStorage(new MyCustomStorage())`.
- Custom Keys => Implement `IEncryptionKeyProvider` and register it using `secure.WithCustomKeyProvider(new MyCustomKeyProvider())`.
- Custom Encryption => Implement `ICryptoProvider` and register a factory using `secure.WithCustomCryptoProvider(keyProvider => new MyCryptoProvider(keyProvider))`.

## License

This project is licensed under the MIT License.

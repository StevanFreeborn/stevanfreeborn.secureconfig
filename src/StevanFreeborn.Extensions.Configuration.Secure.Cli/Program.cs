using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

using StevanFreeborn.Extensions.Configuration.Secure;
using StevanFreeborn.Extensions.Configuration.Secure.Cli;
using StevanFreeborn.Extensions.Configuration.Secure.Cli.Commands;
using StevanFreeborn.Extensions.Configuration.Secure.Cli.Configuration;
using StevanFreeborn.Extensions.Configuration.Secure.Cli.Json;

await Host.CreateDefaultBuilder(args)
  .ConfigureAppConfiguration(static config =>
  {
    config.SetBasePath(AppContext.BaseDirectory)
      .AddJsonFile("appsettings.json", false);
  })
  .ConfigureLogging(static logging => logging.ClearProviders())
  .ConfigureServices((ctx, services) =>
  {
    services.AddSingleton(args);

    services.AddSecureConfig(b =>
    {
      var cliOptions = new SecureConfigCliOptions();
      ctx.Configuration.Bind(cliOptions);

      var profileName = ctx.Configuration.GetValue<string>("profile");
      var profile = SecureConfigProfileResolver.Resolve(cliOptions, profileName);

      b.AddJsonAotContext(CliJsonContext.Default).ApplyProfile(profile);
    });

    services.AddSingleton<ITerminal, Terminal>();
    services.AddSingleton<ICommandFactory, GetCommandFactory>();
    services.AddSingleton<ICommandFactory, SetCommandFactory>();
    services.AddSingleton<ICommandFactory, DeleteCommandFactory>();
    services.AddSingleton<ICommandFactory, ListCommandFactory>();
    services.AddSingleton<ICommandFactory, KeygenCommandFactory>();
    services.AddSingleton<ICommandFactory, InitCommandFactory>();
    services.AddHostedService<SecureConfigCli>();
  })
  .RunConsoleAsync();
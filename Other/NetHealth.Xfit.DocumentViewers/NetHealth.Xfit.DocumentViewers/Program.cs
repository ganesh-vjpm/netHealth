using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Text.Encodings.Web;
using System.Text.Json;
using Azure.Identity;
using System;

namespace NetHealth.Xfit.DocumentViewers
{
	public class Program
	{
		public static void Main(string[] args)
		{
			CreateHostBuilder(args).Build().Run();
		}

		public static IHostBuilder CreateHostBuilder(string[] args) =>
			Host.CreateDefaultBuilder(args)
			.ConfigureLogging(log =>
			{
				log.ClearProviders();
				log.AddJsonConsole(opt =>
				{
					opt.UseUtcTimestamp = true;
					opt.JsonWriterOptions = new JsonWriterOptions() { Indented = false, SkipValidation = true, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };
				});

			})
			.ConfigureAppConfiguration((hostingContext, config) =>
			{
				var env = hostingContext.HostingEnvironment;

				config.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
					.AddJsonFile($"appsettings.{env.EnvironmentName}.json", optional: true, reloadOnChange: true); // optional extra provider
				config.AddEnvironmentVariables(); // overwrites previous values
				var keyVaultEndpoint = Environment.GetEnvironmentVariable("VaultUri");
				
				if(!string.IsNullOrWhiteSpace(keyVaultEndpoint))
					config.AddAzureKeyVault( new Uri(keyVaultEndpoint), new DefaultAzureCredential());
				if (args != null)
				{
					config.AddCommandLine(args);
				}
			})
				.ConfigureWebHostDefaults(webBuilder =>
				{

					webBuilder.UseStartup<Startup>();
				});
	}
}
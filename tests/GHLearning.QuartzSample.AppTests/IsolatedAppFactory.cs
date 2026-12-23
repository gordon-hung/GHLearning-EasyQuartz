using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging.Abstractions;
using Quartz;
using Quartz.Logging;

// Serilog, Sentry and the Quartz scheduler repository are shared by the whole process.
[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace GHLearning.QuartzSample.AppTests;

/// <summary>
/// Hosts the startup pipeline of the app that contains <typeparamref name="TMarker"/> in memory. The scheduler is
/// configured but not started, Serilog only writes to the console, and Sentry and the OpenTelemetry exporters are off.
/// </summary>
public sealed class IsolatedAppFactory<TMarker>(string environment = "Development") : WebApplicationFactory<TMarker>
	where TMarker : class
{
	protected override void ConfigureWebHost(IWebHostBuilder builder)
	{
		// Quartz keeps a static logger factory, which may belong to an app that is already disposed.
		LogContext.SetCurrentLogProvider(NullLoggerFactory.Instance);

		builder
			.UseEnvironment(environment)
			.UseSetting("OTEL_SDK_DISABLED", "true")
			.UseSetting("Sentry:Dsn", string.Empty)
			.UseSetting("Serilog:WriteTo:0:Name", "Console")
			.UseSetting("Serilog:WriteTo:1:Name", "Console")
			.ConfigureTestServices(services =>
			{
				foreach (var descriptor in services
					.Where(x => x.ServiceType == typeof(IHostedService) && (x.ImplementationType ?? x.ImplementationFactory?.Method.DeclaringType)?.Assembly.GetName().Name?.StartsWith("Quartz", StringComparison.Ordinal) == true)
					.ToArray())
				{
					services.Remove(descriptor);
				}

				// Keeps the schedulers of different apps apart.
				services.Configure<QuartzOptions>(options => options.SchedulerName = Guid.NewGuid().ToString());
			});
	}
}

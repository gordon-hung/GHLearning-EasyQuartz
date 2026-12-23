using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using OpenTelemetry;
using OpenTelemetry.Instrumentation.AspNetCore;
using OpenTelemetry.Logs;
using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;
using Quartz;
using Quartz.Impl.Matchers;

namespace GHLearning.QuartzSample.AppTests;

public sealed class ScheduleTests
{
	[Fact]
	public Task AppCronSchedule_Runs_Every_Minute()
		=> AssertCronAsync<AppCronSchedule.Controllers.InfoController>(("PerSecondCronJobHandler", "0 */1 * * * ?"));

	[Fact]
	public Task AppDisallowConcurrentExecution_Runs_Both_Jobs_Every_Second()
		=> AssertCronAsync<AppDisallowConcurrentExecution.Controllers.InfoController>(
			("PerSecondCronJobHandler", "* * * * * ?"),
			("PerSecondCronV2JobHandler", "* * * * * ?"));

	[Fact]
	public Task AppOpenTelemetry_Runs_Every_Second()
		=> AssertCronAsync<AppOpenTelemetry.Controllers.InfoController>(("PerSecondCronJobHandler", "*/1 * * * * ?"));

	[Fact]
	public Task AppSentry_Runs_Both_Jobs_Every_Minute()
		=> AssertCronAsync<AppSentry.Controllers.InfoController>(
			("PerMinuteCronExceptionJobHandler", "0 */1 * * * ?"),
			("PerMinuteCronJobHandler", "0 */1 * * * ?"));

	[Fact]
	public async Task AppSimpleSchedule_Repeats_Every_Second_Forever()
	{
		using var factory = new IsolatedAppFactory<AppSimpleSchedule.Controllers.InfoController>();

		var trigger = Assert.IsAssignableFrom<ISimpleTrigger>(Assert.Single(await GetTriggersAsync(factory.Services)));

		Assert.Equal("PerSecondSimpleJobHandler", trigger.Key.Name);
		Assert.Equal(TimeSpan.FromSeconds(1), trigger.RepeatInterval);
		Assert.Equal(SimpleTriggerRepeatForever, trigger.RepeatCount);
	}

	[Theory]
	[InlineData("/api/info", true)]
	[InlineData("/swagger/index.html", false)]
	[InlineData("/live", false)]
	[InlineData("/metrics", false)]
	[InlineData("/app.js", false)]
	public void AppOpenTelemetry_Only_Traces_Business_Requests(string path, bool expected)
	{
		using var factory = new IsolatedAppFactory<AppOpenTelemetry.Controllers.InfoController>();
		var options = factory.Services.GetRequiredService<IOptionsMonitor<AspNetCoreTraceInstrumentationOptions>>().CurrentValue;
		var context = new DefaultHttpContext();
		context.Request.Path = path;

		Assert.Equal(expected, options.Filter!(context));
	}

	[Fact]
	public void AppOpenTelemetry_Telemetry_Is_Not_Exported()
	{
		using var factory = new IsolatedAppFactory<AppOpenTelemetry.Controllers.InfoController>();

		Assert.All(
			[
				factory.Services.GetRequiredService<TracerProvider>(),
				factory.Services.GetRequiredService<MeterProvider>(),
				factory.Services.GetRequiredService<LoggerProvider>()
			],
			(BaseProvider x) => Assert.StartsWith("Noop", x.GetType().Name));
	}

	private const int SimpleTriggerRepeatForever = -1;

	private static async Task AssertCronAsync<TMarker>(params (string Name, string Cron)[] expected) where TMarker : class
	{
		using var factory = new IsolatedAppFactory<TMarker>();

		var triggers = await GetTriggersAsync(factory.Services).ConfigureAwait(true);

		Assert.Equal(expected, triggers.Cast<ICronTrigger>().Select(x => (x.JobKey.Name, x.CronExpressionString!)).Order());
		Assert.All(triggers.Cast<ICronTrigger>(), x => Assert.Equal(TimeSpan.FromHours(8), x.TimeZone.BaseUtcOffset));
	}

	private static async Task<IReadOnlyCollection<ITrigger>> GetTriggersAsync(IServiceProvider services)
	{
		var scheduler = await services.GetRequiredService<ISchedulerFactory>().GetScheduler().ConfigureAwait(true);
		var triggers = new List<ITrigger>();
		foreach (var key in await scheduler.GetTriggerKeys(GroupMatcher<TriggerKey>.AnyGroup()).ConfigureAwait(true))
		{
			triggers.Add((await scheduler.GetTrigger(key).ConfigureAwait(true))!);
		}

		await scheduler.Shutdown().ConfigureAwait(true);
		return triggers;
	}
}

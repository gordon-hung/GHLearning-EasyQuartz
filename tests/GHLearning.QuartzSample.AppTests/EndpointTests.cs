using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using Quartz.Impl;

namespace GHLearning.QuartzSample.AppTests;

public abstract class EndpointTests<TMarker> where TMarker : class
{
	[Theory]
	[InlineData("Development", "/api/info", HttpStatusCode.OK)]
	[InlineData("Development", "/openapi/v1.json", HttpStatusCode.OK)]
	[InlineData("Production", "/openapi/v1.json", HttpStatusCode.NotFound)]
	public async Task Endpoint_Responds(string environment, string path, HttpStatusCode expected)
	{
		using var factory = new IsolatedAppFactory<TMarker>(environment);
		using var client = factory.CreateClient();

		using var response = await client.GetAsync(path);

		Assert.Equal(expected, response.StatusCode);
	}
}

public sealed class AppCronScheduleTests : EndpointTests<AppCronSchedule.Controllers.InfoController>;

public sealed class AppDisallowConcurrentExecutionTests : EndpointTests<AppDisallowConcurrentExecution.Controllers.InfoController>;

public sealed class AppOpenTelemetryTests : EndpointTests<AppOpenTelemetry.Controllers.InfoController>;

public sealed class AppSentryTests : EndpointTests<AppSentry.Controllers.InfoController>;

public sealed class AppSimpleScheduleTests : EndpointTests<AppSimpleSchedule.Controllers.InfoController>;

public sealed class AppCrystalQuartzTests
{
	[Theory]
	[InlineData("Development")]
	[InlineData("Production")]
	public async Task Root_Redirects_To_Dashboard(string environment)
	{
		using var factory = new IsolatedAppFactory<AppCrystalQuartz.JobHandlers.PerSecondCronJobHandler>(environment);
		using var client = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
		try
		{
			using var root = await client.GetAsync("/");
			using var dashboard = await client.GetAsync("/quartz");

			Assert.Equal("/quartz", root.Headers.Location?.OriginalString);
			Assert.Equal(HttpStatusCode.OK, dashboard.StatusCode);
		}
		finally
		{
			// The dashboard owns a scheduler of its own that the app never stops.
			foreach (var scheduler in SchedulerRepository.Instance.LookupAll())
			{
				await scheduler.Shutdown();
			}
		}
	}

	[Theory]
	[InlineData(null, false)]
	[InlineData("id", true)]
	public void Error_Page_Only_Shows_Known_Request_Id(string? requestId, bool expected)
		=> Assert.Equal(expected, new AppCrystalQuartz.Models.ErrorViewModel { RequestId = requestId }.ShowRequestId);
}

# ghlearning-quartz-sample

[![GitHub Actions](https://github.com/gordon-hung/ghlearning-quartz-sample/actions/workflows/dotnet.yml/badge.svg)](https://github.com/gordon-hung/ghlearning-quartz-sample/actions/workflows/dotnet.yml) [![Ask DeepWiki](https://deepwiki.com/badge.svg)](https://deepwiki.com/gordon-hung/ghlearning-quartz-sample) [![codecov](https://codecov.io/github/gordon-hung/ghlearning-quartz-sample/graph/badge.svg)](https://codecov.io/github/gordon-hung/ghlearning-quartz-sample)

**English** | [繁體中文](README.zh-TW.md)

**Quartz.NET** is an open-source job scheduling library for .NET applications. It lets developers configure when jobs run, how often they repeat, their priority and more, and is widely used wherever work must run on a schedule.

This repository contains one small ASP.NET Core app per Quartz.NET feature, hosted with `Quartz.AspNetCore`. Quartz is pinned to **3.x**.

## Samples

| Project | Demonstrates |
|---|---|
| `GHLearning.QuartzSample.AppSimpleSchedule` | Simple trigger that repeats every second |
| `GHLearning.QuartzSample.AppCronSchedule` | Cron trigger |
| `GHLearning.QuartzSample.AppDisallowConcurrentExecution` | `[DisallowConcurrentExecution]` to stop overlapping runs of the same job |
| `GHLearning.QuartzSample.AppCrystalQuartz` | The CrystalQuartz web dashboard |
| `GHLearning.QuartzSample.AppOpenTelemetry` | Tracing jobs with OpenTelemetry |
| `GHLearning.QuartzSample.AppSentry` | Reporting job exceptions to Sentry |

## Features of Quartz.NET

1. **Simple schedules and triggers** - run jobs daily, weekly, monthly, and so on.
2. **Complex schedules (cron expressions)** - flexible, fine-grained schedules.
3. **Concurrency** - run multiple jobs in parallel and control how many run at once.
4. **Persistence** - persist job state so it survives application restarts.
5. **Distributed scheduling** - share and coordinate jobs across services, a good fit for microservices.

## When to use it

1. **Recurring work** - daily backups, weekly reports, monthly statistics, without manual execution.
2. **Scheduling asynchronous work** - run time-consuming operations (data processing, file uploads) in the background.
3. **Distributed scheduling** - coordinate execution across nodes and avoid duplicate runs.
4. **Flexible scheduling** - complex cron expressions or many jobs with different frequencies.

## How to use it

1. **Install the NuGet package**
   ```shell
   dotnet add package Quartz
   ```

2. **Define a job** - a scheduled task in Quartz.NET is a class that implements `IJob`:
   ```csharp
   public class MyJob : IJob
   {
       public Task Execute(IJobExecutionContext context)
       {
           // business logic goes here
           Console.WriteLine("Job running...");
           return Task.CompletedTask;
       }
   }
   ```

3. **Create a scheduler and trigger**
   ```csharp
   var schedulerFactory = new StdSchedulerFactory();
   var scheduler = await schedulerFactory.GetScheduler();

   var job = JobBuilder.Create<MyJob>()
                       .WithIdentity("myJob", "group1")
                       .Build();

   var trigger = TriggerBuilder.Create()
                               .WithIdentity("myTrigger", "group1")
                               .StartNow()
                               .WithSimpleSchedule(x => x.WithIntervalInSeconds(60).RepeatForever())
                               .Build();

   await scheduler.ScheduleJob(job, trigger);
   await scheduler.Start();
   ```

   `MyJob` now runs every 60 seconds. In ASP.NET Core, the samples register jobs with `services.AddQuartz(...)` and `services.AddQuartzHostedService()` instead.

## Getting started

Prerequisite: [.NET 11 SDK](https://dotnet.microsoft.com/download).

```bash
dotnet build
dotnet test
dotnet run --project src/GHLearning.QuartzSample.AppCronSchedule
```

The tests need no external service: they inspect the configured schedules without starting the scheduler, and Seq, Sentry and the OpenTelemetry exporters are turned off.

## Summary

Quartz.NET is a powerful tool for managing and running scheduled work in .NET. If your application needs timed or scheduled jobs, it is a great choice.

## For AI agents

See [AGENTS.md](AGENTS.md) for repository conventions and commands.

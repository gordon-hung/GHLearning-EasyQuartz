# ghlearning-quartz-sample

[![GitHub Actions](https://github.com/gordon-hung/ghlearning-quartz-sample/actions/workflows/dotnet.yml/badge.svg)](https://github.com/gordon-hung/ghlearning-quartz-sample/actions/workflows/dotnet.yml) [![Ask DeepWiki](https://deepwiki.com/badge.svg)](https://deepwiki.com/gordon-hung/ghlearning-quartz-sample) [![codecov](https://codecov.io/github/gordon-hung/ghlearning-quartz-sample/graph/badge.svg)](https://codecov.io/github/gordon-hung/ghlearning-quartz-sample)

[English](README.md) | **繁體中文**

**Quartz.NET** 是一個開源的排程函式庫，用來在 .NET 應用程式中安排與執行定時任務。它提供強大而彈性的功能，讓開發者設定任務的執行時間、重複頻率、優先順序等，廣泛應用於需要定時執行任務的場景。

本儲存庫針對每個 Quartz.NET 功能各提供一個小型 ASP.NET Core 應用程式，以 `Quartz.AspNetCore` 託管。Quartz 固定在 **3.x**。

## 範例

| 專案 | 示範內容 |
|---|---|
| `GHLearning.QuartzSample.AppSimpleSchedule` | 每秒重複的 Simple trigger |
| `GHLearning.QuartzSample.AppCronSchedule` | Cron trigger |
| `GHLearning.QuartzSample.AppDisallowConcurrentExecution` | 以 `[DisallowConcurrentExecution]` 避免同一個 Job 重疊執行 |
| `GHLearning.QuartzSample.AppCrystalQuartz` | CrystalQuartz 網頁儀表板 |
| `GHLearning.QuartzSample.AppOpenTelemetry` | 以 OpenTelemetry 追蹤 Job |
| `GHLearning.QuartzSample.AppSentry` | 將 Job 例外回報至 Sentry |

## Quartz.NET 的功能

1. **簡單的排程與觸發器（Triggers）**：設定任務每天、每週、每月等執行。
2. **複雜的排程（Cron 表達式）**：以 Cron 表達式設定更彈性、更精細的排程。
3. **並行處理**：支援多個任務並行執行，並可控制同時執行的數量。
4. **持久化（Persistence）**：保存任務狀態，避免應用程式重啟後遺失。
5. **分散式排程**：在多個服務間共享與調度任務，適合微服務架構。

## 使用時機

1. **定期執行的任務**：例如每天自動備份資料、每週寄送報表、每月統計，減少手動執行。
2. **非同步任務的排程**：將耗時操作（資料處理、檔案上傳等）排程在背景執行。
3. **分散式排程**：在多個節點間協調任務執行，避免重複執行。
4. **彈性的排程需求**：需要複雜的 Cron 表達式或多種不同頻率的任務時。

## 如何使用

1. **安裝 NuGet 套件**
   ```shell
   dotnet add package Quartz
   ```

2. **定義 Job 類別**：在 Quartz.NET 中，定時執行的任務稱為 `Job`，需實作 `IJob` 介面：
   ```csharp
   public class MyJob : IJob
   {
       public Task Execute(IJobExecutionContext context)
       {
           // 在這裡執行業務邏輯
           Console.WriteLine("任務執行中...");
           return Task.CompletedTask;
       }
   }
   ```

3. **建立排程與觸發器**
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

   這樣 `MyJob` 就會每 60 秒執行一次。在 ASP.NET Core 中，範例改以 `services.AddQuartz(...)` 與 `services.AddQuartzHostedService()` 註冊 Job。

## 快速開始

需求：[.NET 11 SDK](https://dotnet.microsoft.com/download)。

```bash
dotnet build
dotnet test
dotnet run --project src/GHLearning.QuartzSample.AppCronSchedule
```

執行測試不需要外部服務：測試只檢查排程設定而不啟動排程器，並停用 Seq、Sentry 與 OpenTelemetry 匯出。

## 總結

Quartz.NET 是在 .NET 中管理與執行定時任務的強大工具。如果應用程式需要處理定時或排程工作，Quartz.NET 是很好的選擇。

## 給 AI agent

儲存庫慣例與指令請見 [AGENTS.md](AGENTS.md)。

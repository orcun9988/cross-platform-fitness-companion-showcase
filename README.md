# PulseTrack - Cross-Platform Fitness Companion Showcase

A .NET MAUI portfolio snapshot for a local-first fitness companion spanning nutrition, workouts, body metrics, sleep and progress tracking.

> **Portfolio snapshot:** the complete application, proprietary reference datasets, external service integrations, personal-health workflows and production configuration remain private. This repository intentionally contains only a representative model and view-model excerpt.

## Real application capture

![PulseTrack running Windows dashboard](docs/images/dashboard-runtime.png)

This image was captured directly from a running Windows build of the private .NET MAUI application. It is not a design mockup. The portfolio capture mode injects fictional fitness values and does not read or publish personal health records.

## Product scope demonstrated by the private application

- Cross-platform .NET MAUI application targeting Android, iOS, Windows and macOS
- C# + XAML with MVVM separation and dependency injection
- Nutrition/macronutrient logging and a large local food reference dataset
- Workout plans, exercise history, personal records and rest timers
- Body measurements, hydration, sleep, mood and weekly summaries
- Local persistence, exports, notifications and offline-friendly workflows
- Custom controls, converters, theming and platform-specific services

## Architecture

```mermaid
flowchart TD
    A[XAML Views] --> B[ViewModels]
    B --> C[Domain Services]
    C --> D[Local Database]
    C --> E[Platform Health APIs]
    C --> F[Optional Remote Services]
    B --> G[Notifications and Export]
```

## Included code

- `showcase/DailySummary.cs` - immutable daily aggregate
- `showcase/DashboardViewModel.cs` - small observable presentation example

Data stores, health-service adapters, remote endpoints and recommendation logic are omitted.

## Privacy and safety

- No API keys, user data, medical records or personal identifiers
- No external account configuration or production service endpoints
- No proprietary databases or full recommendation logic
- No AI-agent files or private development notes
- Clean public history independent from the private repository

## Technology

.NET MAUI, C#, XAML, MVVM, dependency injection, SQLite-style persistence, platform APIs and Git.

## Status

The complete application is maintained privately; this repository is a deliberately limited public engineering showcase. Not a medical device and not intended for diagnosis or treatment.

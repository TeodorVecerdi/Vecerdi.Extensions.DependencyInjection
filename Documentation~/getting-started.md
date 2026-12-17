---
title: Getting started
description: Requirements, installation, and registering your first services with the package.
order: 1
tags: [getting-started, registration]
sources:
  - Vecerdi.Extensions.DependencyInjection/ServiceManager.cs
  - Vecerdi.Extensions.DependencyInjection/Vecerdi.Extensions.DependencyInjection.csproj
---

# Getting started

The package is a thin layer over `Microsoft.Extensions.DependencyInjection`: a `ServiceManager` that builds the
container at startup, plus the glue that hands services to `MonoBehaviour`s. There is no bootstrap component to place
in a scene.

## Requirements

- **Unity 7**, compiling scripts with MSBuild, which is the default there.
- **The NuGet host patch.** The package uses `Microsoft.Extensions.DependencyInjection`,
  `Microsoft.Extensions.Hosting.Abstractions`, `Microsoft.Extensions.Configuration` and
  `Microsoft.Extensions.Logging.Abstractions`. They are `PackageReference`s in its projects and Unity restores them, but
  its editor doesn't load their assemblies on its own. Install the patch with
  [UnityRoslynUpdater](https://github.com/TeodorVecerdi/UnityRoslynUpdater)'s `nuget` operation (`--only nuget`).

The NuGet versions come from the `Directory.Packages.props` of the project that holds this package, or from the one in
this repository when there is none.

## Installation

The package is embedded rather than installed from a registry: add the repository under `Assets/` as a git submodule
(or copy it). Each assembly is a hand-written project in a folder of its own:

| Assembly | Purpose |
|---|---|
| `Vecerdi.Extensions.DependencyInjection` | The container, injection, `MonoBehaviour` integration |
| `Vecerdi.Extensions.Lifetime` | [Code lifetime](code-lifetime.md); no references, usable on its own |
| `Vecerdi.Extensions.DependencyInjection.Analyzers` | Roslyn DLL in `Vecerdi.Extensions.DependencyInjection/Analyzers/`, applied automatically: the [injector generator](source-generation.md) and the [VDI0008 analyzer](monobehaviour-services.md#how-singletons-resolve) |

### Referencing it

Assembly definitions, and scripts outside any, reach the package once the project imports its `Package.Build.targets`.
Create `UnityProject.Build.targets` in the project's root folder, beside `Assets`, or add the line to the one you have:

```xml
<Project>
    <Import Project="$(MSBuildThisFileDirectory)Assets/**/Package.Build.targets" />
</Project>
```

Scripts outside any assembly definition can then use the package directly, and an assembly definition lists
`Vecerdi.Extensions.DependencyInjection` and `Vecerdi.Extensions.Lifetime` as it needs them. A hand-written project
references them by path, or by name with the lookup in
[Vecerdi.Extensions.Logging's README](https://github.com/TeodorVecerdi/Vecerdi.Extensions.Logging#embedded-under-assets).

## Registering services

Register from a `[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]` method. The
callbacks only queue; the container is built at `BeforeSplashScreen` from everything queued by then.

```csharp
using Microsoft.Extensions.DependencyInjection;
using UnityEngine;
using Vecerdi.Extensions.DependencyInjection;

public static class GameServices {
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Register() {
        ServiceManager.RegisterServices((services, configuration) => {
            services.AddSingleton<IScoreService, ScoreService>();
            services.AddMonoBehaviourSingleton<AudioDirector>();
            services.AddHostedService<SaveGameAutosaver>();
        });
    }
}
```

Logging is optional. With an `ILogger<T>` registered (`services.AddLogging(...)`), `ServiceManager` reports
hosted-service failures through it; without one, they go straight to the Unity console.

Split registrations across features with your own `IServiceCollection` extension methods, and call them from one
composition root.

## Configuration

`ServiceManager.RegisterConfiguration` adds sources to the `IConfigurationManager` before any registration callback
runs, so `RegisterServices` sees the complete configuration. The result is also registered as `IConfiguration`.

```csharp
ServiceManager.RegisterConfiguration(configuration => {
    configuration.AddInMemoryCollection(new Dictionary<string, string?> { ["Audio:MasterVolume"] = "0.8" });
});
```

Any `Microsoft.Extensions.Configuration` source works; add the package that provides it (JSON files, environment
variables, …) to your project.

## Next steps

- [Injection](injection.md): how `MonoBehaviour`s receive services.
- [MonoBehaviour services](monobehaviour-services.md): registering components as services.
- [Lifecycle](lifecycle.md): what runs when, and how teardown works.

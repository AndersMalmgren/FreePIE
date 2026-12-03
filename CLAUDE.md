# CLAUDE.md

Guidelines for Claude Code when working in the FreePIE repository.

## Project overview

FreePIE (Programmable Input Emulator) bridges and emulates input devices. Users write IronPython scripts in a WPF editor; the scripts read from and write to device plugins (mouse, keyboard, joystick, vJoy, Wiimote, TrackIR, Android, ...).

- .NET 10 (`net10.0-windows`), 64-bit only, C# with `LangVersion` pinned to 7.3 in `Directory.Build.props`
- SDK-style `.csproj` files with `PackageReference`. Shared settings are in `Directory.Build.props` and `Directory.Build.targets`
- IronPython 2.7.12 as the script engine, with its standard library from the `IronPython.StdLib` package in `pylib`, Microsoft.Extensions.DependencyInjection for DI, Caliburn.Micro (MVVM) + AvalonDock + AvalonEdit for the GUI
- MSTest 4 + NSubstitute for tests
- License: GPLv2

### Solution layout

| Project | Purpose |
|---|---|
| `FreePIE.Core.Contracts` | Public plugin API (`IPlugin`, `GlobalType`/`Global` attributes, `Deprecated`). Third-party plugins compile against this, so treat changes as breaking. |
| `FreePIE.Core` | Script engine (`ScriptEngine/Python`), code completion and AST analysis, globals/script helpers, persistence, settings, `EventAggregator`, service registrations in `Services/ServiceBootstrapper.cs` |
| `FreePIE.Core.Plugins` | Built-in device plugins (`*Plugin.cs` + a `*Global` class exposed to scripts). Help files in `Help/*.rtf` |
| `FreePIE.GUI` | WPF app: `Shells/`, `Views/` (View + ViewModel pairs), `Events/`, `Result/` (Caliburn coroutines), `Bootstrap/` |
| `FreePIE.GUI.CodeCompletion` | Completion popup control for AvalonEdit |
| `FreePIE.Console` | Headless console host |
| `FreePIE.WorkerHost` | Exe that runs a plugin worker (the TrackIR `NPClient` reader) in its own process. Copied next to the hosts' exe through a project reference, loads the plugins assembly from `plugins` |
| `FreePIE.Tests.Core`, `FreePIE.Tests.Core.Plugins` | Unit tests |
| `FreePIE.Tests.Test` | Test infrastructure (`TestBase` with a service collection + NSubstitute helpers) |
| `Lib/` | Third-party binaries (vJoy, SDKs, the patched `IronPython.dll`). Do not modify. |
| `BuildTools/` | `Installer/` (WiX v6 MSI, and the Burn bundle `FreePIE.Setup.exe` that downloads missing .NET and VC++ runtimes; `build_installer.bat` builds both), the version script, and `RuntimeFiles.targets`, the native DLLs, help and pylib copied next to the exe. |

## Build and test

```bash
dotnet build FreePIE.sln -c Debug -v:minimal -nologo
```

```bash
dotnet test FreePIE.sln --no-build
```

Add `--filter Name=<Name>` to run a single test. Everything is x64 (`PlatformTarget` in `Directory.Build.props`), and the test host follows it. Native DLLs that FreePIE loads must be 64-bit; plugins whose SDK only exists for 32-bit fail through `NativeSdk` in `FreePIE.Core.Plugins`.

All tests are expected to pass. Tests must not depend on hardware or drivers being installed.

The version is `1.12.<git commit count>` from `BuildTools/get_git_version.xml`. Projects with `<GenerateVersionInfo>true</GenerateVersionInfo>` get it through a `VersionInfo.cs` that `Directory.Build.targets` writes into `obj`.

## Working with the project files

- `.cs` and `.xaml` files are picked up automatically, don't list them in the `.csproj`. Images used as WPF resources still need a `<Resource>` item.
- Files the app needs at runtime that no project references (native DLLs, help, pylib) go in `BuildTools/RuntimeFiles.targets`.
- New services must be registered in `ServiceBootstrapper` (Core) or the GUI `BootStrapper`. Nothing is resolved implicitly: concrete classes such as view models need their own registration too. The container is built with `ValidateOnBuild`, and `ServiceBootstrapperTests` catches missing registrations in Core.
- New plugins go in `FreePIE.Core.Plugins`, inherit `Plugin`, are decorated with `[GlobalType(Type = typeof(XxxGlobal))]`, and get a help file in `Help/`.
- Package dependencies of the plugins are copied to the `plugins` folder with a `deps.json` (`EnableDynamicLoading`), and `PluginInvoker` resolves them from there. They don't belong next to the exe.
- Keep `FreePIE.Core.Contracts` backward compatible. Mark obsolete script-facing members with `[Deprecated(...)]` instead of removing them.
- Don't add NuGet packages or upgrade framework/library versions without asking.

## Coding style

Follow the style of the surrounding code. When in doubt, copy what the nearest similar file does. Do not reformat or "modernize" code you are not otherwise changing.

### Formatting
- 4 spaces, no tabs. CRLF line endings, UTF-8 with BOM (match existing files).
- Allman braces (opening brace on its own line) for types, members and blocks.
- Single-statement `if`/`foreach` bodies are usually written without braces on the next line:
  ```csharp
  if (pluginTypes != null)
      return pluginTypes;
  ```
- `using` directives at the top, outside the namespace, `System.*` first and then alphabetical. Remove unused usings in files you touch.
- One public type per file, file name = type name, folder = namespace (`FreePIE.Core.ScriptEngine.Python.Ast` lives in `FreePIE.Core/ScriptEngine/Python/Ast/`).

### Naming
- Types, methods, properties, events, public constants: `PascalCase`. Interfaces prefixed with `I`.
- Private fields: `camelCase` **without** underscore prefix; assign in constructors with `this.field = field;`.
- Private constants: `PascalCase` in new code (older files have `camelCase` consts, leave them).
- Locals and parameters: `camelCase`. Use `var` when the type is obvious.
- Events published on the event aggregator: `XxxEvent` classes in an `Events` folder.
- Script-facing global members follow the scripting API (often lowercase, e.g. `x`, `setPressed`), not C# conventions. Don't rename them.

### Language usage
- Stay within C# 7.3 on .NET 10. No nullable reference types, records, `switch` expressions, file-scoped namespaces, etc.
- Properties are mostly written as `get { return x; }`; expression-bodied members are rare. Follow the file you are in.
- LINQ and method-group style (`.Select(Assembly.LoadFile)`, `.ForEach(SetPluginProperties)`) is common and preferred over manual loops when it reads well.
- Constructor injection; use `Func<T>` factories for transient instances (see `MainMenuViewModel`). Register them with `AddFactory<T>()`, or `AddTypeFactory<T>()` for a `Func<Type, T>` that creates types only known at runtime (plugins, script helpers).
- Fields that never change after construction are `readonly`.
- Communicate between components through `IEventAggregator` / `IHandle<T>` rather than direct references.
- GUI: View/ViewModel pairs by Caliburn naming convention (`FooView.xaml` + `FooViewModel.cs`), ViewModels derive from `PropertyChangedBase`/`Screen` and use `NotifyOfPropertyChange(() => Prop)`.
- No XML doc comments (`///`); the codebase doesn't use them.

### Tests
- MSTest (`[TestClass]`, `[TestMethod]`, `[TestInitialize]`, `Assert.ThrowsExactly<T>`), NSubstitute (`Substitute.For<T>()`, `x.Method(Arg.Any<T>()).Returns(...)`).
- Derive from `TestBase` when you need the container helpers (`Get<T>`, which creates the type with what the test registered, and `Stub<T>`, which registers a substitute).
- Test method names are sentences in snake case describing behavior: `Names_are_filtered_by_what_has_been_written`. BDD-style classes (`When_listing_all_core_plugin_types` with a `Context()` initializer) also exist; match the file you add to.
- Add or update tests for changes in `FreePIE.Core` logic (script engine, code completion, AST, filters).

## Comments

Comments explain **why**, the code explains **how**.

- Write a comment only when the reason behind the code isn't obvious: threading constraints, IronPython quirks, workarounds for device/SDK bugs, non-obvious performance trade-offs, why something must be called in a particular order.
- Don't write comments that restate what the code does, narrate a change ("added X", "fixed Y", "new method"), or label obvious sections.
- Good (from `PythonScriptDebugger`):
  ```csharp
  // Must be called by the script thread before it ends, tracing that is left on slows down all scripts
  ```
- Bad:
  ```csharp
  // Loop through all plugins and set properties
  plugins.ForEach(SetPluginProperties);
  ```
- Style: `//` line comments, sentence case, short. No commented-out code.

## Git and commits

- **Always ask before committing.** Never commit, amend, push, or create branches/PRs unless the user has explicitly said yes for that specific change.
- **Before each commit, review the diff and remove unnecessary comments** you added: anything that describes *what/how* instead of *why*, change-narration, leftover debug notes, and commented-out code. Keep only comments that explain non-obvious reasons.
- Also check the diff for stray debug output, unused usings, and accidental formatting churn in untouched lines.
- Make sure the solution builds and the tests pass before proposing a commit.
- Commit messages: short imperative English summary, as in the existing history (e.g. `Analyze the script in the background during code completion`). Reference an issue as `#123 ...` when there is one.
- Work goes on `feature/<name>` branches and is merged to `master` via pull request.
- Never commit `.vs/`, `bin/`, `obj/`, `TestResults/`, `Output*/`, `packages/` or `*.user` files.

global using TUnit.Core;
global using Avalonia.Headless.TUnit;

using Avalonia.Headless;
using Avalonia.Headless.UnitTests;

[assembly: AvaloniaTestApplication(typeof(TestApplication))]
[assembly: AvaloniaTestIsolation(AvaloniaTestIsolationLevel.PerAssembly)]
[assembly: AvaloniaTest]

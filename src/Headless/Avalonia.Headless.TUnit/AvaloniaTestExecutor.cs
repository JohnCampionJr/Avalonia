using System;
using System.Threading.Tasks;
using TUnit.Core;
using TUnit.Core.Interfaces;

namespace Avalonia.Headless.TUnit;

/// <summary>
/// Routes the test body and all per-test (<c>[Before(Test)]</c>/<c>[After(Test)]</c>) hooks through the
/// <see cref="AvaloniaTestPipeline"/> associated with the current <see cref="TestContext"/>.
/// Class/assembly/session hooks have no <see cref="TestContext"/> and therefore fall through to direct
/// execution — same as the existing XUnit and NUnit packages.
/// </summary>
public sealed class AvaloniaTestExecutor : ITestExecutor, IHookExecutor
{
    public int Order => 0;

    public ValueTask ExecuteTest(TestContext context, Func<ValueTask> action)
        => Dispatch(context, action);

    public ValueTask ExecuteBeforeTestHook(MethodMetadata hookMethodInfo, TestContext context, Func<ValueTask> action)
        => Dispatch(context, action);

    public ValueTask ExecuteAfterTestHook(MethodMetadata hookMethodInfo, TestContext context, Func<ValueTask> action)
        => Dispatch(context, action);

    // Class/assembly/session-scope hooks have no test pipeline — run them directly.
    public ValueTask ExecuteBeforeTestDiscoveryHook(MethodMetadata hookMethodInfo, BeforeTestDiscoveryContext context, Func<ValueTask> action)
        => action();

    public ValueTask ExecuteBeforeTestSessionHook(MethodMetadata hookMethodInfo, TestSessionContext context, Func<ValueTask> action)
        => action();

    public ValueTask ExecuteBeforeAssemblyHook(MethodMetadata hookMethodInfo, AssemblyHookContext context, Func<ValueTask> action)
        => action();

    public ValueTask ExecuteBeforeClassHook(MethodMetadata hookMethodInfo, ClassHookContext context, Func<ValueTask> action)
        => action();

    public ValueTask ExecuteAfterTestDiscoveryHook(MethodMetadata hookMethodInfo, TestDiscoveryContext context, Func<ValueTask> action)
        => action();

    public ValueTask ExecuteAfterTestSessionHook(MethodMetadata hookMethodInfo, TestSessionContext context, Func<ValueTask> action)
        => action();

    public ValueTask ExecuteAfterAssemblyHook(MethodMetadata hookMethodInfo, AssemblyHookContext context, Func<ValueTask> action)
        => action();

    public ValueTask ExecuteAfterClassHook(MethodMetadata hookMethodInfo, ClassHookContext context, Func<ValueTask> action)
        => action();

    private static ValueTask Dispatch(TestContext context, Func<ValueTask> action)
    {
        var pipeline = AvaloniaTestPipeline.TryGetCurrent(context);
        if (pipeline is null)
        {
            return action();
        }

        // The action originates on a TUnit worker thread where TestContext.Current is set; the
        // pipeline pumps work on the Avalonia dispatcher thread where it isn't, so we restore
        // it via MakeCurrent() inside the work item.
        return pipeline.Run(async () =>
        {
            using (context.MakeCurrent())
            {
                await action().ConfigureAwait(false);
            }
        });
    }
}

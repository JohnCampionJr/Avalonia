#if NUNIT || TUNIT

using System.Threading.Tasks;

namespace Avalonia.Headless.UnitTests;

public class AsyncSetupTests
{
    private static int s_instanceCount;

#if NUNIT
    [SetUp]
#elif TUNIT
    [Before(Test)]
#endif
    public async Task SetUp()
    {
        await Task.Delay(100);
        ++s_instanceCount;
    }

#if NUNIT
    [AvaloniaTest, TestCase(1), TestCase(2)]
#elif TUNIT
    [Test, Arguments(1), Arguments(2)]
#endif
    public void Async_Setup_TearDown_Should_Work(int index)
    {
        AssertHelper.Equal(1, s_instanceCount);
    }

#if NUNIT
    [TearDown]
#elif TUNIT
    [After(Test)]
#endif
    public async Task TearDown()
    {
        await Task.Delay(100);
        --s_instanceCount;
    }
}

#endif

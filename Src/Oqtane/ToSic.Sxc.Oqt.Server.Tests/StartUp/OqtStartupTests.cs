using System;
using System.Collections.Generic;
using Microsoft.Extensions.DependencyInjection;
using ToSic.Sxc.Oqt.Server.Installation;
using ToSic.Sxc.Oqt.Server.StartUp;
using ToSic.Sys.Boot;
using ToSic.Sys.DI;
using ToSic.Sys.Run.Startup;
using ToSic.Sys.Services;

namespace ToSic.Sxc.Oqt.StartUp;

public class OqtStartupTests
{
    [Fact]
    public void RunBootProcesses_DisposesScopedDependency_AfterStartup()
    {
        var dependency = new ScopedDependency();
        using var provider = new ServiceCollection()
            .AddSysCore()
            .AddScoped(_ => dependency)
            .AddTransient<IBootProcess, FakeBootProcess>()
            .BuildServiceProvider(validateScopes: true);

        OqtStartup.RunBootProcesses(provider.GetSysServiceProvider());

        Equal(["run", "dispose"], dependency.Calls);
    }

    [Fact]
    public void AddSxcOqtane_DoesNotShareGlobalTypesCheck_BetweenRenderScopes()
    {
        using var provider = new ServiceCollection()
            .AddSxcOqtane()
            .AddSysCoreDiAllTac()
            .BuildServiceProvider(validateScopes: true);
        using var first = provider.CreateScope();
        using var second = provider.CreateScope();

        var check = first.GetSysServiceProvider().GetRequiredService<GlobalTypesCheck>();

        NotSame(check, second.GetSysServiceProvider().GetRequiredService<GlobalTypesCheck>());
    }

    private sealed class FakeBootProcess(ScopedDependency dependency) : ServiceBase("Test.Boot"), IBootProcess
    {
        public string NameId => Log.NameId;
        public BootPhase Phase => BootPhase.Loading;
        public int Priority => 100;
        public void Run() => dependency.Calls.Add("run");
    }

    private sealed class ScopedDependency : IDisposable
    {
        public List<string> Calls { get; } = [];
        public void Dispose() => Calls.Add("dispose");
    }
}

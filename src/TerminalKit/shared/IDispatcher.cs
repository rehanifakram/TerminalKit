using System;
using System.Threading.Tasks;

namespace TerminalKit;

internal interface IDispatcher
{
    // Property
    string RunningMethodName { get; }

    // Method
    void Dispatch(Action action);
    Task DispatchAsync(Action action);
    void Skip();
    void SkipAll();
    void Shutdown();
}


using System;
using System.Threading.Tasks;
using System.Windows;

namespace SlotMachine.Services
{
    /*
    Provides an interface for invoking actions on the UI thread.
    Useful for updating UI-bound properties from background tasks.
    */ 
    public interface IDispatcherService
    {
        Task InvokeAsync(Action action);
    }

    /*
    Implementation of IDispatcherService that uses
    WPF's Application.Current.Dispatcher to run actions
    on the main UI thread.
    */ 
    public class DispatcherService : IDispatcherService
    {
        public Task InvokeAsync(Action action)
        {
            return Application.Current.Dispatcher.InvokeAsync(action).Task;
        }
    }
}

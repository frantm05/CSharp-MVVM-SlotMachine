using System;
using System.Windows.Input;

namespace SlotMachine.Commands
{
    /*
    Class that binds UI elements
    to methods in viewmodels, including conditions
    to check if an action can be executed.
    */
    public class RelayCommand : ICommand
    {
        private readonly Action<object> execute;
        private readonly Func<object, bool> canExecute;

        public RelayCommand(Action<object> execute, Func<object, bool> canExecute = null)
        {
            this.execute = execute;
            this.canExecute = canExecute;
        }

        public bool CanExecute(object parameter)
        {
            return canExecute == null || canExecute(parameter);
        }

        public void Execute(object parameter)
        {
            execute?.Invoke(parameter);
        }

        /*
        This event is part of the ICommand interface.
        It helps notify the UI when conditions for executing change.
        */
        public event EventHandler CanExecuteChanged
        {
            add => CommandManager.RequerySuggested += value;
            remove => CommandManager.RequerySuggested -= value;
        }
    }
}

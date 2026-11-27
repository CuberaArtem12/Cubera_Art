using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Kursova.Command
{
    internal class AsyncRelayCommand: ICommand
    {
        private Func<object,Task> executeAsync;
        private Func<object, bool> canExecute;
        private bool isExecuting;

        public AsyncRelayCommand(Func<object, Task> executeAsync, Func<object, bool> canExecute = null)
        {
            this.executeAsync = executeAsync?? throw new ArgumentNullException(nameof(executeAsync));
            this.canExecute = canExecute;
        }

        public event EventHandler? CanExecuteChanged
        {
            add => CommandManager.RequerySuggested += value;
            remove => CommandManager.RequerySuggested -= value;
        }

        public bool CanExecute(object? parameter)
        {
            return !isExecuting && (canExecute == null || canExecute(parameter));
        }

        public async void Execute(object? parameter)
        {
            if (!CanExecute(parameter))
                return;
            isExecuting = true;
            CommandManager.InvalidateRequerySuggested();
            try
            {
                await executeAsync(parameter);
            }
            finally {
                isExecuting = false;
                CommandManager.InvalidateRequerySuggested();
            }
        }
    }
}

using System;
using System.Windows.Input;

namespace CoworkingIS.Commands
{
    /// <summary>
    /// RelayCommand с поддержкой Action и Action<object>
    /// </summary>
    public class RelayCommand : ICommand
    {
        private readonly Action _execute;
        private readonly Action<object> _executeWithParam;
        private readonly Func<bool> _canExecute;
        private readonly Predicate<object> _canExecuteWithParam;
        private readonly bool _hasParameter;

        // Конструктор БЕЗ параметра
        public RelayCommand(Action execute, Func<bool> canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
            _hasParameter = false;
        }

        // Конструктор С параметром
        public RelayCommand(Action<object> execute, Predicate<object> canExecute = null)
        {
            _executeWithParam = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecuteWithParam = canExecute;
            _hasParameter = true;
        }

        public bool CanExecute(object parameter)
        {
            if (_hasParameter)
                return _canExecuteWithParam == null || _canExecuteWithParam(parameter);
            else
                return _canExecute == null || _canExecute();
        }

        public void Execute(object parameter)
        {
            if (_hasParameter)
                _executeWithParam(parameter);
            else
                _execute();
        }

        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        /// <summary>
        /// Принудительно вызвать перепроверку CanExecute
        /// </summary>
        public void RaiseCanExecuteChanged()
        {
            CommandManager.InvalidateRequerySuggested();
        }
    }
}
using PracticaTask3.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaTask3
{
    public class NavigationService
    {
        private readonly Stack<ViewModelBase> _stack = new();

        public IReadOnlyCollection<ViewModelBase> Stack => _stack;

        public void NavigateTo<T>(T viewModel, Action<T>? action = null) where T : ViewModelBase
        {
            action?.Invoke(viewModel);
            _stack.Push(viewModel);
            OnCurrentChanged?.Invoke(viewModel);
        }

        public void GoBack(int steps = 1)
        {
            if (steps < 1) return;

            for (int i = 0; i < steps && _stack.Count > 0; i++)
                _stack.Pop();

            var top = _stack.Count > 0 ? _stack.Peek() : null;
            OnCurrentChanged?.Invoke(top);
        }

        public event Action<ViewModelBase?>? OnCurrentChanged;
    }
}

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace PracticaTask3.ViewModels
{
    public partial class MainWindowViewModel : ViewModelBase
    {
        public static NavigationService Navigation { get; } = new NavigationService();

        [ObservableProperty]
        private ViewModelBase currentPage;

        public MainWindowViewModel()
        {
            Navigation.OnCurrentChanged += vm => CurrentPage = vm ?? new AuthorizationViewModel();

            var start = new AuthorizationViewModel();
            Navigation.NavigateTo(start);
        }

        [RelayCommand]
        private void GoToAuthorization()
        {
            Navigation.NavigateTo(new AuthorizationViewModel());
        }

        [RelayCommand]
        private void GoToRegistration()
        {
            Navigation.NavigateTo(new RegistrationViewModel());
        }

        [RelayCommand]
        private void GoBack(int steps = 1)
        {
            Navigation.GoBack(steps);
        }

        /* Ранняя навигация
          [ObservableProperty]
                ViewModelBase currentPage;

                [RelayCommand]
                private void GoToAuthorization()
                {
                    CurrentPage = new AuthorizationViewModel();
                }

                [RelayCommand]
                private void GoToRegistration()
                {
                    CurrentPage = new RegistrationViewModel();
                }*/
    }
}

using ViewModels.Interfaces;

namespace Views.Interfaces;

internal interface INavigationPage {
    public static abstract Type Type { get; }
    public IPage ViewModel { get; }

    public Task OnNavigationReInvoke();
}

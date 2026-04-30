using MauiMvvmContactsApp.ViewModels;
using MauiMvvmContactsApp.Views;

namespace MauiMvvmContactsApp;

public partial class App : Application
{
    public static ContactsViewModel SharedContactsViewModel { get; } = new ContactsViewModel();

    public App()
    {
        InitializeComponent();
        MainPage = new NavigationPage(new AddContactPage());
    }
}

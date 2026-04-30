namespace MauiMvvmContactsApp.Views;

public partial class AddContactPage : ContentPage
{
    public AddContactPage()
    {
        InitializeComponent();
        BindingContext = App.SharedContactsViewModel;
    }
}

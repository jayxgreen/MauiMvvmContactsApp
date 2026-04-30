using ContactModel = MauiMvvmContactsApp.Models.Contact;
using MauiMvvmContactsApp.Models;

namespace MauiMvvmContactsApp.Views;

public partial class ContactsPage : ContentPage
{
    public ContactsPage()
    {
        InitializeComponent();
        BindingContext = App.SharedContactsViewModel;
    }

    private async void OnContactSelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is ContactModel contact)
        {
            await App.SharedContactsViewModel.ShowDetailsCommand.ExecuteAsync(contact);
            ((CollectionView)sender).SelectedItem = null;
        }
    }
}

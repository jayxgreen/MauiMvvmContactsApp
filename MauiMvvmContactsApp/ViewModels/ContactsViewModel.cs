using ContactModel = MauiMvvmContactsApp.Models.Contact;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiMvvmContactsApp.Models;
using MauiMvvmContactsApp.Views;

namespace MauiMvvmContactsApp.ViewModels;

public partial class ContactsViewModel : ObservableObject
{
    public ObservableCollection<ContactModel> Contacts { get; } = new();

    [ObservableProperty]
    private string name = string.Empty;

    [ObservableProperty]
    private string email = string.Empty;

    [ObservableProperty]
    private string phone = string.Empty;

    [ObservableProperty]
    private string description = string.Empty;

    [ObservableProperty]
    private ContactModel? selectedContact;

    [ObservableProperty]
    private bool isEditing;

    [ObservableProperty]
    private string statusMessage = string.Empty;

    public ContactsViewModel()
    {
        Contacts.Add(new ContactModel
        {
            Name = "Jay Green",
            Email = "jay.green@example.com",
            Phone = "513-555-0142",
            Description = "Sample contact included so the list page displays data before adding more contacts."
        });
    }

    [RelayCommand]
    private async Task SaveContact()
    {
        if (string.IsNullOrWhiteSpace(Name) ||
            string.IsNullOrWhiteSpace(Email) ||
            string.IsNullOrWhiteSpace(Phone) ||
            string.IsNullOrWhiteSpace(Description))
        {
            StatusMessage = "Please fill out every field before saving.";
            return;
        }

        Contacts.Add(new ContactModel
        {
            Name = Name.Trim(),
            Email = Email.Trim(),
            Phone = Phone.Trim(),
            Description = Description.Trim()
        });

        Name = string.Empty;
        Email = string.Empty;
        Phone = string.Empty;
        Description = string.Empty;
        StatusMessage = string.Empty;

        await Application.Current!.MainPage!.Navigation.PushAsync(new ContactsPage());
    }

    [RelayCommand]
    private async Task GoToAddContact()
    {
        await Application.Current!.MainPage!.Navigation.PushAsync(new AddContactPage());
    }

    [RelayCommand]
    private async Task ShowDetails(ContactModel contact)
    {
        if (contact is null)
            return;

        SelectedContact = contact;
        IsEditing = false;
        StatusMessage = string.Empty;
        await Application.Current!.MainPage!.Navigation.PushAsync(new ContactDetailsPage());
    }

    [RelayCommand]
    private async Task BackToContacts()
    {
        await Application.Current!.MainPage!.Navigation.PopAsync();
    }

    [RelayCommand]
    private void EditContact()
    {
        IsEditing = true;
        StatusMessage = "Editing is turned on. Update the fields and tap Save Changes.";
    }

    [RelayCommand]
    private void SaveChanges()
    {
        IsEditing = false;
        StatusMessage = "Contact updated successfully.";
    }
}

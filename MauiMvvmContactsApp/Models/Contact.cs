using CommunityToolkit.Mvvm.ComponentModel;

namespace MauiMvvmContactsApp.Models;

public partial class Contact : ObservableObject
{
    [ObservableProperty]
    private string name = string.Empty;

    [ObservableProperty]
    private string email = string.Empty;

    [ObservableProperty]
    private string phone = string.Empty;

    [ObservableProperty]
    private string description = string.Empty;
}

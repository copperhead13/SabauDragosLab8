using SabauDragosLab7.Models;

namespace SabauDragosLab7;

public partial class ListPage : ContentPage
{
    public ListPage()
    {
        InitializeComponent();
    }

    async void OnSaveButtonClicked(object sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;

        if (string.IsNullOrWhiteSpace(slist.Description))
        {
            await DisplayAlert("Validation Error", "Please enter a description for the shopping list", "OK");
            return;
        }

        try
        {
            slist.Date = DateTime.UtcNow;
            await App.Database.SaveShopListAsync(slist);
            await DisplayAlert("Success", "Shopping list saved successfully!", "OK");
            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Failed to save: {ex.Message}", "OK");
        }
    }

    async void OnDeleteButtonClicked(object sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;

        if (slist.ID == 0)
        {
            await DisplayAlert("Information", "This list hasn't been saved yet, nothing to delete", "OK");
            await Navigation.PopAsync();
            return;
        }

        bool answer = await DisplayAlert("Confirm Delete", "Are you sure you want to delete this shopping list?", "Yes", "No");

        if (answer)
        {
            try
            {
                await App.Database.DeleteShopListAsync(slist);
                await DisplayAlert("Success", "Shopping list deleted successfully!", "OK");
                await Navigation.PopAsync();
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Failed to delete: {ex.Message}", "OK");
            }
        }
    }
}
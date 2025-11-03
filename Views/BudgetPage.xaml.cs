using BudgetApp.State;
using System.Globalization;

namespace BudgetApp.Views;

public partial class BudgetPage : ContentPage
{
    public BudgetPage()
    {
        InitializeComponent();
        MonthPicker.Date = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        Load();
    }

    void Load()
    {
        var b = AppState.GetBudget(MonthPicker.Date);
        BudgetEntry.Text = b == 0 ? "" : b.ToString("0.##", CultureInfo.InvariantCulture);
        InfoLbl.Text = b == 0 ? "Aucun budget défini pour ce mois." : $"Budget actuel : {b:0.##} €";
        InfoLbl.TextColor = Colors.Gray;
    }

    void OnSetCurrent(object sender, EventArgs e)
    {
        MonthPicker.Date = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        Load();
    }

    async void OnSave(object sender, EventArgs e)
    {
        if (!double.TryParse(BudgetEntry.Text?.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var b) || b < 0)
        {
            InfoLbl.Text = "Montant invalide.";
            InfoLbl.TextColor = Colors.Red;
            return;
        }
        AppState.SetBudget(MonthPicker.Date, b);
        Load();
        await DisplayAlert("Budget", "Budget enregistré ✅", "OK");
    }
}

using BudgetApp.State;
using System.Globalization;

namespace BudgetApp.Views;

public partial class ExpenseFormPage : ContentPage
{
    public ExpenseFormPage()
    {
        InitializeComponent();
        CategoryPicker.ItemsSource = AppState.Categories.Select(c => $"{c.Icon} {c.Name}").ToList();
        CategoryPicker.SelectedIndex = 0;
        DatePicker.Date = DateTime.Today;
    }

    async void OnSave(object sender, EventArgs e)
    {
        ErrorLbl.IsVisible = false;

        if (!double.TryParse(AmountEntry.Text?.Replace(',', '.'),
            NumberStyles.Any, CultureInfo.InvariantCulture, out var amount) || amount <= 0)
        {
            ErrorLbl.Text = "Montant invalide.";
            ErrorLbl.IsVisible = true;
            return;
        }
        if (CategoryPicker.SelectedIndex < 0)
        {
            ErrorLbl.Text = "Choisis une catégorie.";
            ErrorLbl.IsVisible = true;
            return;
        }

        var cat = AppState.Categories[CategoryPicker.SelectedIndex];

        var exp = new Expense
        {
            Id = (AppState.Expenses.LastOrDefault()?.Id ?? 0) + 1,
            Amount = amount,
            CategoryId = cat.Id,
            Date = DatePicker.Date,
            Note = NoteEditor.Text ?? ""
        };

        // ⬇️ ajoute en déduisant ou non du budget selon le switch
        AppState.AddExpense(exp, deductFromBudget: DeductSwitch.IsToggled);

        await Shell.Current.GoToAsync("..");

    }

    async void OnCancel(object sender, EventArgs e) => await Shell.Current.GoToAsync("..");
}

using BudgetApp.State;

namespace BudgetApp.Views;

public partial class ExpensesPage : ContentPage
{
    // Petit ViewModel pour la liste
    class ExpenseVM
    {
        public int Id { get; set; }
        public string Icon { get; set; } = "";
        public string Category { get; set; } = "";
        public string Note { get; set; } = "";
        public string AmountText { get; set; } = "";
    }

    DateTime _month = DateTime.Today;

    public ExpensesPage()
    {
        InitializeComponent();
        MonthPicker.Date = new DateTime(_month.Year, _month.Month, 1);
        Load();
    }

    void OnFilter(object sender, EventArgs e)
    {
        _month = MonthPicker.Date;
        Load();
    }

    void Load()
    {
        var items = AppState.ExpensesOfMonth(_month)
            .OrderByDescending(e => e.Date)
            .Select(e => new ExpenseVM
            {
                Id = e.Id,
                Icon = AppState.CatIcon(e.CategoryId),
                Category = $"{AppState.CatName(e.CategoryId)} • {e.Date:dd MMM}",
                Note = string.IsNullOrWhiteSpace(e.Note) ? "" : e.Note,
                AmountText = $"-{e.Amount:0.##} €"
            })
            .ToList();

        List.ItemsSource = items;
        EmptyLbl.IsVisible = items.Count == 0;
    }

    async void OnAddExpense(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(ExpenseFormPage));
    }

    // Signature EXACTE attendue par SwipeItem.Invoked
    async void OnDelete(object sender, EventArgs e)
    {
        if (sender is SwipeItem si && si.BindingContext is ExpenseVM vm)
        {
            var exp = AppState.Expenses.FirstOrDefault(x => x.Id == vm.Id);
            if (exp == null) return;

            bool refund = await DisplayAlert(
                "Supprimer",
                "Supprimer cette dépense ?\nRécréditer le budget du mois ?",
                "Supprimer + Récréditer",
                "Supprimer seulement"
            );

            AppState.RemoveExpense(exp, refundToBudget: refund);
            Load();
        }
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        Load();
    }
}

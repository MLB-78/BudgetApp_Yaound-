using BudgetApp.State;

namespace BudgetApp.Views;

public partial class DashboardPage : ContentPage
{
    DateTime _month = DateTime.Today;

    public DashboardPage()
    {
        InitializeComponent();
        MonthPicker.Date = new DateTime(_month.Year, _month.Month, 1);
        Refresh();
    }

    void OnApplyMonth(object sender, EventArgs e)
    {
        _month = MonthPicker.Date;
        Refresh();
    }

    void Refresh()
    {
        var budget = AppState.GetBudget(_month);
        var spent = AppState.TotalSpent(_month);
        var left = Math.Max(0, budget - spent);

        BudgetLbl.Text  = $"{budget:0.##} €";
        SpentLbl.Text   = $"{spent:0.##} €";
        LeftLbl.Text    = $"{left:0.##} €";

        double pct = budget <= 0 ? 0 : Math.Min(1, spent / budget);
        Progress.Progress = pct;
        PercentLbl.Text = budget <= 0 ? "Budget non défini" : $"Utilisé : {spent / budget:P0}";

        var items = AppState.ExpensesOfMonth(_month)
            .OrderByDescending(e => e.Date)
            .Take(5)
            .Select(e => new {
                Icon = AppState.CatIcon(e.CategoryId),
                Category = AppState.CatName(e.CategoryId),
                Note = string.IsNullOrWhiteSpace(e.Note) ? $"{e.Date:dd MMM}" : $"{e.Date:dd MMM} · {e.Note}",
                Amount = $"-{e.Amount:0.##} €"
            }).ToList();
        PreviewList.ItemsSource = items;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        Refresh();
    }
}

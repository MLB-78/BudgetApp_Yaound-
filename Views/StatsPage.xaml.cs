using BudgetApp.State;

namespace BudgetApp.Views;

public partial class StatsPage : ContentPage
{
    DateTime _month = DateTime.Today;

    public StatsPage()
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
        var budget = AppState.GetBudget(_month);
        var spent = AppState.TotalSpent(_month);

        BudgetLbl.Text = $"{budget:0.##} €";
        SpentLbl.Text  = $"{spent:0.##} €";

        var inMonth = AppState.ExpensesOfMonth(_month).ToList();
        var totals = AppState.Categories
            .Select(c =>
            {
                var sum = inMonth.Where(e => e.CategoryId == c.Id).Sum(e => e.Amount);
                double percent = spent <= 0 ? 0 : sum / spent;
                return new
                {
                    c.Name,
                    c.Icon,
                    AmountText = $"{sum:0.##} €",
                    Percent = percent,
                    PercentText = $"• {(percent*100):0}%"
                };
            })
            .OrderByDescending(x => double.Parse(x.AmountText.Replace(" €", "")))
            .ToList();

        CatList.ItemsSource = totals;
    }
}

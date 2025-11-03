using System.Collections.ObjectModel;

namespace BudgetApp.State;

public class Category { public int Id { get; set; } public string Name { get; set; } = ""; public string Color { get; set; } = "#8E8E93"; public string Icon { get; set; } = "🧾"; }
public class Expense { public int Id { get; set; } public double Amount { get; set; } public int CategoryId { get; set; } public DateTime Date { get; set; } = DateTime.Today; public string Note { get; set; } = ""; }

public static class AppState
{
    public static ObservableCollection<Expense> Expenses { get; } = new();
    public static List<Category> Categories { get; } = new()
    {
        new Category{ Id=1, Name="Courses",  Color="#34C759", Icon="🛒"},
        new Category{ Id=2, Name="Loyer",    Color="#FF9F0A", Icon="🏠"},
        new Category{ Id=3, Name="Transport",Color="#0A84FF", Icon="🚌"},
        new Category{ Id=4, Name="Loisirs",  Color="#BF5AF2", Icon="🎮"},
    };

    // Budget par mois : "YYYY-MM" -> montant
    public static Dictionary<string, double> Budgets { get; } = new();

    public static string MonthKey(DateTime d) => $"{d:yyyy-MM}";
    public static double GetBudget(DateTime month) =>
        Budgets.TryGetValue(MonthKey(new DateTime(month.Year, month.Month, 1)), out var b) ? b : 0;

    public static void SetBudget(DateTime month, double amount) =>
        Budgets[MonthKey(new DateTime(month.Year, month.Month, 1))] = Math.Max(0, amount);

    public static IEnumerable<Expense> ExpensesOfMonth(DateTime month)
    {
        var first = new DateTime(month.Year, month.Month, 1);
        var next = first.AddMonths(1);
        return Expenses.Where(e => e.Date >= first && e.Date < next);
    }

    public static double TotalSpent(DateTime month) => ExpensesOfMonth(month).Sum(e => e.Amount);

    public static string CatName(int id) => Categories.FirstOrDefault(c => c.Id == id)?.Name ?? "Catégorie";
    public static string CatColor(int id) => Categories.FirstOrDefault(c => c.Id == id)?.Color ?? "#8E8E93";
    public static string CatIcon(int id) => Categories.FirstOrDefault(c => c.Id == id)?.Icon  ?? "🧾";

    // --- AJOUTER / SUPPRIMER avec impact sur le budget du mois ---
    public static void AddExpense(Expense e, bool deductFromBudget = false)
    {
        Expenses.Add(e);
        if (deductFromBudget)
        {
            var month = new DateTime(e.Date.Year, e.Date.Month, 1);
            var current = GetBudget(month);
            SetBudget(month, Math.Max(0, current - e.Amount));
        }
    }

    public static void RemoveExpense(Expense e, bool refundToBudget = false)
    {
        if (Expenses.Remove(e) && refundToBudget)
        {
            var month = new DateTime(e.Date.Year, e.Date.Month, 1);
            var current = GetBudget(month);
            SetBudget(month, current + e.Amount);
        }
    }

}



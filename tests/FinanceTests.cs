using Xunit;

public class FinanceTests : IDisposable
{
    readonly string file = Path.Combine(Path.GetTempPath(), $"finance-{Guid.NewGuid()}.json");
    readonly DateOnly march = new(2026, 3, 10);

    public void Dispose() => File.Delete(file);

    [Fact]
    public void CalculatesTheMonth()
    {
        var finance = new Finance(file);
        finance.Add(march, "Salary", "Work", 3000);
        finance.Add(march, "Market", "Food", -450.75m);
        finance.Add(march, "Bakery", "food", -20.25m);
        finance.Add(march, "Bus", "Transport", -100);
        finance.Add(march.AddMonths(1), "Rent", "Home", -900);

        var summary = finance.Summarize(2026, 3);
        Assert.Equal(3000, summary.Income);
        Assert.Equal(571, summary.Expenses);
        Assert.Equal(2429, summary.Balance);
        Assert.Equal(["Food", "Transport"], summary.ByCategory.Keys);
        Assert.Equal(471, summary.ByCategory["Food"]);
        Assert.Equal(1529, finance.Balance);
    }

    [Fact]
    public void KeepsDataInTheFile()
    {
        var first = new Finance(file);
        first.Add(march, "Pão de queijo", "Comida", -12.30m);
        first.Language = "pt";

        var second = new Finance(file);
        Assert.Equal("Pão de queijo", second.All.Single().Description);
        Assert.Equal(-12.30m, second.Balance);
        Assert.Equal("pt", second.Language);
    }

    [Fact]
    public void ShowsNewestFirst()
    {
        var finance = new Finance(file);
        finance.Add(march, "b", "x", 1);
        finance.Add(march.AddDays(-1), "a", "x", 1);
        finance.Add(march, "c", "x", 1);
        Assert.Equal(["c", "b", "a"], finance.All.Select(t => t.Description));
    }

    [Theory]
    [InlineData("", "x", 1, "required")]
    [InlineData("x", "  ", 1, "required")]
    [InlineData("x", "x", 0, "badAmount")]
    [InlineData("x", "x", 1.234, "badAmount")]
    [InlineData("x", "x", -2e9, "badAmount")]
    public void RefusesInvalidTransactions(string description, string category, double amount, string error)
    {
        var finance = new Finance(file);
        var exception = Assert.Throws<FinanceException>(() => finance.Add(march, description, category, (decimal)amount));
        Assert.Equal(error, exception.Message);
        Assert.Empty(finance.All);
    }

    [Fact]
    public void Removes()
    {
        var finance = new Finance(file);
        finance.Add(march, "x", "x", 1);
        finance.Remove(1);
        Assert.Empty(finance.All);
        Assert.Throws<FinanceException>(() => finance.Remove(1));
    }

    [Fact]
    public void DoesNotTouchADamagedFile()
    {
        File.WriteAllText(file, "{ broken");
        Assert.Throws<FinanceException>(() => new Finance(file));
        Assert.Equal("{ broken", File.ReadAllText(file));
    }

    [Fact]
    public void HasEveryTextInBothLanguages()
    {
        Assert.All(Texts.Table, row => Assert.True(row.Length == 3 && row.All(text => text != ""), row[0]));
        Assert.Equal(Texts.Table.Count(), Texts.Table.Select(row => row[0]).Distinct().Count());
    }

    [Fact]
    public void FormatsMoneyByLanguage()
    {
        Assert.Equal("-R$1,234.50", (-1234.5m).ToString("C", Texts.Culture("en")));
        Assert.Equal("-R$ 1.234,50", (-1234.5m).ToString("C", Texts.Culture("pt")).Replace('\u00a0', ' '));
    }
}

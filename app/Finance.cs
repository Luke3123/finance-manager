using System.Text.Json;

public record Transaction(int Id, DateOnly Date, string Description, string Category, decimal Amount)
{
    public bool IsIncome => Amount > 0;
}

public record Summary(decimal Income, decimal Expenses, Dictionary<string, decimal> ByCategory)
{
    public decimal Balance => Income - Expenses;
}

// Message is the key of the text in Texts.cs
public class FinanceException(string key) : Exception(key);

public class Finance
{
    class Data
    {
        public string Language { get; set; } = "en";
        public List<Transaction> Transactions { get; set; } = [];
    }

    readonly string file;
    readonly Data data = new();

    public Finance(string file)
    {
        this.file = file;
        if (!File.Exists(file)) return;
        try
        {
            data = JsonSerializer.Deserialize<Data>(File.ReadAllText(file)) ?? new();
        }
        catch (JsonException)
        {
            // better to stop here than to overwrite the file later
            throw new FinanceException("badFile");
        }
    }

    public string Language
    {
        get => data.Language;
        set { data.Language = value; Save(); }
    }

    // newest first
    public IEnumerable<Transaction> All => data.Transactions.OrderByDescending(t => t.Date).ThenByDescending(t => t.Id);

    public decimal Balance => data.Transactions.Sum(t => t.Amount);

    public IEnumerable<Transaction> Month(int year, int month) =>
        All.Where(t => t.Date.Year == year && t.Date.Month == month);

    // negative amount is an expense
    public Transaction Add(DateOnly date, string description, string category, decimal amount)
    {
        description = description.Trim();
        category = category.Trim();
        if (description == "" || category == "") throw new FinanceException("required");
        if (amount == 0 || Math.Abs(amount) > 1_000_000_000 || decimal.Round(amount, 2) != amount)
            throw new FinanceException("badAmount");

        // "food" and "Food" are the same category
        category = data.Transactions.Select(t => t.Category)
            .FirstOrDefault(c => c.Equals(category, StringComparison.OrdinalIgnoreCase)) ?? category;

        int id = data.Transactions.Select(t => t.Id).DefaultIfEmpty().Max() + 1;
        var transaction = new Transaction(id, date, description, category, amount);
        data.Transactions.Add(transaction);
        Save();
        return transaction;
    }

    public void Remove(int id)
    {
        if (data.Transactions.RemoveAll(t => t.Id == id) == 0) throw new FinanceException("notFound");
        Save();
    }

    public Summary Summarize(int year, int month)
    {
        var transactions = Month(year, month).ToList();
        return new Summary(
            transactions.Where(t => t.IsIncome).Sum(t => t.Amount),
            -transactions.Where(t => !t.IsIncome).Sum(t => t.Amount),
            transactions.Where(t => !t.IsIncome)
                .GroupBy(t => t.Category)
                .OrderBy(g => g.Sum(t => t.Amount))
                .ToDictionary(g => g.Key, g => -g.Sum(t => t.Amount)));
    }

    void Save()
    {
        // saves to another file first, so a crash does not lose the data
        var temporary = Path.ChangeExtension(file, ".tmp");
        File.WriteAllText(temporary, JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true }));
        File.Move(temporary, file, overwrite: true);
    }
}

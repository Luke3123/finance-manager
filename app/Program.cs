using System.Globalization;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

Finance finance;
try
{
    finance = new Finance("finance.json");
}
catch (FinanceException error)
{
    Console.WriteLine(Texts.Get("error", "en") + Texts.Get(error.Message, "en"));
    return 1;
}

string T(string key) => Texts.Get(key, finance.Language);
CultureInfo Culture() => Texts.Culture(finance.Language);

string Ask(string key, string suggestion = "")
{
    Console.Write(T(key) + (suggestion == "" ? ": " : $" [{suggestion}]: "));
    var answer = Console.ReadLine() ?? throw new EndOfStreamException();
    return answer.Trim() == "" ? suggestion : answer.Trim();
}

int AskNumber(string key, int min, int max, string suggestion = "") =>
    int.TryParse(Ask(key, suggestion), out int number) && number >= min && number <= max
        ? number
        : throw new FinanceException("badNumber");

void Add(int sign)
{
    var description = Ask("description");
    var category = Ask("category");
    // no thousands separator, so 1.500 is not read as 1500 or 1.5 by accident
    if (!decimal.TryParse(Ask("amount"), NumberStyles.AllowDecimalPoint, Culture(), out decimal amount))
        throw new FinanceException("badAmount");
    var today = DateTime.Today.ToString("d", Culture());
    if (!DateOnly.TryParse(Ask("date", today), Culture(), out var date)) throw new FinanceException("badDate");
    finance.Add(date, description, category, amount * sign);
    Console.WriteLine(T("saved"));
}

void Show(IEnumerable<Transaction> transactions)
{
    if (!transactions.Any()) Console.WriteLine(T("empty"));
    foreach (var t in transactions)
        Console.WriteLine($"{t.Id,4}  {t.Date.ToString("d", Culture()),-11} {t.Description,-26} {t.Category,-16} {t.Amount.ToString("C", Culture()),16}");
}

void ShowMonth()
{
    int month = AskNumber("month", 1, 12, DateTime.Today.Month.ToString());
    int year = AskNumber("year", 1900, 2200, DateTime.Today.Year.ToString());
    Show(finance.Month(year, month));

    var summary = finance.Summarize(year, month);
    string Money(decimal value) => value.ToString("C", Culture());
    Console.WriteLine();
    Console.WriteLine($"{T("income"),-10} {Money(summary.Income),16}");
    Console.WriteLine($"{T("expenses"),-10} {Money(summary.Expenses),16}");
    Console.WriteLine($"{T("balance"),-10} {Money(summary.Balance),16}");
    Console.WriteLine();
    foreach (var (category, total) in summary.ByCategory)
    {
        var bar = new string('█', (int)Math.Ceiling(total / summary.Expenses * 30));
        Console.WriteLine($"{category,-16} {bar,-30} {Money(total)}");
    }
}

Console.WriteLine(T("title"));
while (true)
{
    Console.WriteLine($"\n{T("balance")}: {finance.Balance.ToString("C", Culture())}\n{T("menu")}");
    try
    {
        switch (Ask("option"))
        {
            case "1": Add(1); break;
            case "2": Add(-1); break;
            case "3": Show(finance.All); break;
            case "4": ShowMonth(); break;
            case "5":
                finance.Remove(AskNumber("id", 1, int.MaxValue));
                Console.WriteLine(T("saved"));
                break;
            case "l": finance.Language = finance.Language == "pt" ? "en" : "pt"; break;
            case "0": return 0;
            default: throw new FinanceException("badOption");
        }
    }
    catch (FinanceException error)
    {
        Console.WriteLine(T("error") + T(error.Message));
    }
    catch (EndOfStreamException)
    {
        return 0;
    }
}

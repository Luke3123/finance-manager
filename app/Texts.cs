using System.Globalization;

public static class Texts
{
    // key, english, portuguese
    static readonly string[][] table =
    [
        ["title", "Finance manager - by Lucas Freitas da Cruz", "Controle financeiro - por Lucas Freitas da Cruz"],
        ["menu", "1 income  2 expense  3 history  4 month  5 remove  l português  0 exit",
                 "1 receita  2 despesa  3 histórico  4 mês  5 remover  l english  0 sair"],
        ["option", "Option", "Opção"],
        ["balance", "Balance", "Saldo"],
        ["description", "Description", "Descrição"],
        ["category", "Category", "Categoria"],
        ["amount", "Amount", "Valor"],
        ["date", "Date", "Data"],
        ["month", "Month (1 to 12)", "Mês (1 a 12)"],
        ["year", "Year", "Ano"],
        ["id", "Id", "Id"],
        ["income", "Income", "Receitas"],
        ["expenses", "Expenses", "Despesas"],
        ["saved", "Saved.", "Salvo."],
        ["empty", "Nothing here yet.", "Nada aqui ainda."],
        ["error", "Error: ", "Erro: "],
        ["required", "description and category are required", "descrição e categoria são obrigatórias"],
        ["badAmount", "type an amount like 10.50", "digite um valor como 10,50"],
        ["badDate", "type a date like 12/31/2026", "digite uma data como 31/12/2026"],
        ["badNumber", "type a valid number", "digite um número válido"],
        ["badOption", "this option does not exist", "essa opção não existe"],
        ["notFound", "there is no transaction with this id", "não existe lançamento com esse id"],
        ["badFile", "finance.json is damaged", "o finance.json está danificado"],
    ];

    public static IEnumerable<string[]> Table => table;

    public static string Get(string key, string language) =>
        table.First(row => row[0] == key)[language == "pt" ? 2 : 1];

    // dates and numbers follow the language, but the money is always in reais
    public static CultureInfo Culture(string language)
    {
        var culture = (CultureInfo)CultureInfo.GetCultureInfo(language == "pt" ? "pt-BR" : "en-US").Clone();
        culture.NumberFormat.CurrencySymbol = "R$";
        culture.NumberFormat.CurrencyNegativePattern = language == "pt" ? 9 : 1;
        return culture;
    }
}

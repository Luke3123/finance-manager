# Finance manager

[Português](README.pt-BR.md)

Terminal program in C# to write down income and expenses and see where the money went each month.

```
Income           R$3,500.00
Expenses           R$516.35
Balance          R$2,983.65

Food             █████████████████████████      R$420.35
Transport        ██████                         R$96.00
```

Everything is saved in `finance.json`, in the folder where you run it. It works in English and Portuguese (option `l`), and dates and decimals follow the language. The money is always in reais.

## How to run

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```
git clone https://github.com/lukasscruzz/finance-manager.git
cd finance-manager
dotnet run --project app
```

## Tests

```
dotnet run --project tests
```

## How it works

`Finance.cs` has the rules and the file, `Program.cs` is the menu and `Texts.cs` has the texts. The amounts use `decimal`, because `double` gets cents wrong.

You can add and remove, but not edit. To fix a mistake, remove it and add again.

Lucas Freitas da Cruz

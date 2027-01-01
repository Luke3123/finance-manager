# Controle financeiro

[English](README.md)

Programa de terminal em C# para anotar receitas e despesas e ver para onde foi o dinheiro de cada mês.

```
Receitas        R$ 3.500,00
Despesas          R$ 516,35
Saldo           R$ 2.983,65

Comida           █████████████████████████      R$ 420,35
Transporte       ██████                         R$ 96,00
```

Tudo fica salvo no `finance.json`, na pasta onde você roda o programa. Funciona em português e inglês (opção `l`), e as datas e decimais seguem o idioma. O dinheiro é sempre em reais.

## Como rodar

Precisa do [SDK do .NET 10](https://dotnet.microsoft.com/download).

```
git clone https://github.com/lukasscruzz/finance-manager.git
cd finance-manager
dotnet run --project app
```

## Testes

```
dotnet run --project tests
```

## Como funciona

O `Finance.cs` tem as regras e o arquivo, o `Program.cs` é o menu e o `Texts.cs` tem os textos. Os valores usam `decimal`, porque `double` erra nos centavos.

Dá para adicionar e remover, mas não editar. Para corrigir um erro, remova e adicione de novo.

Lucas Freitas da Cruz

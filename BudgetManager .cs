

using Spectre.Console;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace BudgetTracker
{
    internal class BudgetManager
    {

        public List<Transaction> Transactions;
    // add balance

        public BudgetManager()
        {
            Transactions = new List<Transaction>();
        }

        public void AddTransaction()
        {
            AnsiConsole.MarkupLine("[yellow]Add transaktion. (write E to exit)[/]");
            string description = AnsiConsole.Prompt(
                         new TextPrompt<string>("Description:"));
            if (description.ToLower() == "e") { AnsiConsole.MarkupLine("[red]Exeting to menu..[/]"); return; }

            bool isCorrectNumber = false;
            double amount = 0;
            while (!isCorrectNumber)
            {


                string amountInput = AnsiConsole.Prompt(
                             new TextPrompt<string>("Belopp?")
        );

                if (amountInput.ToLower() == "e") isCorrectNumber = true;

                if (!double.TryParse(amountInput, out amount))
                {
                    if (amountInput.ToLower() == "e")
                    {
                        AnsiConsole.MarkupLine("[red]Exeting to menu..[/]");
                        return;
                    }
                    else
                    {
                        AnsiConsole.MarkupLine("[red]Ogiltigt belopp. Försök igen.[/]");
                    }

                }
                else
                {
                    isCorrectNumber = true;
                }
            }

            string category = AnsiConsole.Prompt(
                         new TextPrompt<string>("Category?"));
            if (category.ToLower() == "e")
            {
                AnsiConsole.MarkupLine("[red]Exeting to menu..[/]");
                return;
            }
            string date = DateTime.Now.ToString("yyyy-MM-dd HH:mm");


            Transaction transaction = new Transaction
            {
                Description = description,
                Amount = amount,
                Category = category,
                Date = date
            };
            transaction.ShowInfo();

            string confirmation = AnsiConsole.Prompt(
                        new TextPrompt<string>("Do you want to save this information? ([green]y[/]/[red]n[/])")
                            .Validate(input =>
                                input.ToLower() == "y" || input.ToLower() == "n"
                                    ? ValidationResult.Success()
                                    : ValidationResult.Error("[red]Please enter y or n[/]")
                            )
                    );

            if (confirmation.ToLower() == "y")
            {
                Transactions.Add(transaction);
                AnsiConsole.MarkupLine("[green]Transaction saved![/]");
            }
            else
            {
                AnsiConsole.MarkupLine("[yellow]Transaction declined.[/]");
            }


        }
        public void ShowAll()
        {
            bool isShowing = true;
            while (isShowing)
            {
                if (Transactions.Count == 0)
                {
                    AnsiConsole.MarkupLine("[red]No transaction history.[/]");
                }
                else
                {
                    foreach (Transaction t in Transactions)
                    {
                        var table = new Table();
                        table.AddColumn("Fält");
                        table.AddColumn("Värde");

                        table.AddRow("Description", t.Description);
                        table.AddRow("Amount", t.Amount.ToString());
                        table.AddRow("Category", t.Category);
                        table.AddRow("Date", t.Date);

                        var panel = new Panel(table)
                        {
                            Border = BoxBorder.Rounded,
                            Header = new PanelHeader("Transaktion", Justify.Center),
                        };

                        AnsiConsole.Write(panel);
                    }
                }
                string input = AnsiConsole.Prompt(
                            new TextPrompt<string>("[green]enter [red]E[/] to go back to menu[/]")
   );

                if (input.ToLower() == "e")
                {
                    isShowing = false;
                    AnsiConsole.MarkupLine("[red]Exeting to menu...[/]");
                }

            }
        }
        public void CalculateBalance()
        {
            Console.WriteLine("Coming soon..");
        }
        public void DeleteTransaction()
        {
            Console.WriteLine("Coming soon..");
        }
    }
}

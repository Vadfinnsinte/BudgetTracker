

using Spectre.Console;



namespace BudgetTracker
{
    internal class BudgetManager
    {

        public List<Transaction> Transactions;
        public double Balance = 0;

        public BudgetManager()
        {
            Transactions = new List<Transaction>();
        }

        public void AddTransaction()
        {
            AnsiConsole.MarkupLine("[yellow]Add transaction. (write E to exit)[/]");
            string description = AnsiConsole.Prompt(
                         new TextPrompt<string>("Description:"));
            if (description.ToLower() == "e") { AnsiConsole.MarkupLine("[red]Exiting to menu..[/]"); return; }

            bool isCorrectNumber = false; // keeps Amount running until canceled or correct input.
            double amount = 0;

            while (!isCorrectNumber)
            {
                string amountInput = AnsiConsole.Prompt(
                             new TextPrompt<string>("Amount(in usd):")
                 );

                if (amountInput.ToLower() == "e") isCorrectNumber = true;

                if (!double.TryParse(amountInput, out amount))
                {
                    if (amountInput.ToLower() == "e")
                    {
                        AnsiConsole.MarkupLine("[red]Exiting to menu..[/]");
                        return;
                    }
                    else
                    {
                        AnsiConsole.MarkupLine("[red]Invalid amount. Please try again.[/]");
                    }

                }
                else
                {
                    isCorrectNumber = true;
                }
            }

            string category = AnsiConsole.Prompt(
                         new TextPrompt<string>("Category:"));
            if (category.ToLower() == "e")
            {
                AnsiConsole.MarkupLine("[red]Exiting to menu..[/]");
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
                    ); // Validate the user wants to save transaction.

            if (confirmation.ToLower() == "y")
            {
                Transactions.Add(transaction);
                AnsiConsole.MarkupLine("[green]Transaction saved![/]");
                Balance += transaction.Amount;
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
                        t.ShowInfo();
                    }
                }
                if (Close()) return;

            }
        }
        public void CalculateBalance()
        {
            var color = Balance >= 0 ? "green" : "red";

            var panel = new Panel($"[{color}]Your Balance is {Balance} USD[/]")
                     .Border(BoxBorder.Rounded)
                     .BorderColor(Color.Green);
            AnsiConsole.Write(panel);
            Close();

        }
        public bool Close()
        {
            AnsiConsole.MarkupLine("[yellow]Press [green]E[/] to exit to menu...[/]");

            ConsoleKeyInfo keyInfo = Console.ReadKey(intercept: true);

            if (keyInfo.Key == ConsoleKey.E)
            {
                AnsiConsole.MarkupLine("\n[red]Exiting to menu...[/]");

                return true;
            }
            return false;
        }
        public void DeleteTransaction()
        {
            Console.WriteLine("Coming soon..");
        }
    }
}

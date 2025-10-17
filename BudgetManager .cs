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

            string categoryChoice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[blue]Category:[/]")
                    .HighlightStyle(new Style(Color.Green))
                    .AddChoices(new[] { "Paycheck", "Bills", "Food", "Medicin", "Misc", "Back to main menu", })
            );

            if (categoryChoice.ToLower() == "back to main menu")
            {
                AnsiConsole.MarkupLine("[red]Exiting to menu..[/]");
                return;
            }

            string date = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
            string category = categoryChoice;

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
            if (Transactions.Count == 0)
            {
                AnsiConsole.MarkupLine("[red]No transaction history.[/]");
                return;
            }

            string sortChoice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[blue]Sort transactions by:[/]")
                    .AddChoices(new[] { "Date", "Amount", "Category", "No Sort" })
            );


            List<Transaction> sortedTransactions = Transactions.ToList();

            switch (sortChoice)
            {
                case "Date":
                    sortedTransactions = sortedTransactions.OrderBy(t => t.Date).ToList();
                    break;
                case "Amount":
                    sortedTransactions = sortedTransactions.OrderByDescending(t => t.Amount).ToList();
                    break;
                case "Category":
                    sortedTransactions = sortedTransactions.OrderBy(t => t.Category).ToList();
                    break;
                case "No Sort":
                default:
                    break;
            }

            bool isShowing = true;
            while (isShowing)
            {
                foreach (Transaction t in sortedTransactions)
                {
                    t.ShowInfo();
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
            if (Transactions.Count == 0)
            {
                AnsiConsole.MarkupLine("[red]No transactions to delete.[/]");
                return;
            }


            var choices = new List<string> { "[red]Back to menu[/]" };
            choices.AddRange(Transactions
                .Select((t, i) => $"{i + 1}. | {t.Description} | {t.Amount} USD | {t.Category} | {t.Date} |")); // Creates a list of strings to work as choises for selectionPromt.

            string selection = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[blue]Select a transaction to delete:[/]")
                    .HighlightStyle(new Style(Color.Green))
                    .PageSize(10)
                    .AddChoices(choices)
            );


            if (selection == "[yellow]Back[/]")
            {
                AnsiConsole.MarkupLine("[red]Returning to menu...[/]");
                return;
            }
            else
            {

                int indexToDelete = choices.IndexOf(selection) - 1;


                var confirm = AnsiConsole.Prompt(
                    new TextPrompt<string>($"Are you sure you want to delete this transaction? ([green]y[/]/[red]n[/])")
                        .Validate(input => input.ToLower() == "y" || input.ToLower() == "n"
                            ? ValidationResult.Success()
                            : ValidationResult.Error("[red]Please enter y or n[/]"))
                );

                if (confirm.ToLower() == "y")
                {

                    Balance -= Transactions[indexToDelete].Amount;

                    Transactions.RemoveAt(indexToDelete);
                    AnsiConsole.MarkupLine("[green]Transaction deleted![/]");
                }
                else
                {
                    AnsiConsole.MarkupLine("[yellow]Deletion cancelled.[/]");
                }

            }

        }
        public void ShowStatistics()
        {
            int numberOfTransactions = Transactions.Count;
            double totalExpenses = 0;
            double totalIncome = 0;

            foreach(Transaction t in Transactions)
            {
                if (t.Amount < 0)
                {
                    totalExpenses += t.Amount;
                }
                else
                {
                    totalIncome += t.Amount;
                }
            }
            var text = new Markup(
                $"[yellow]Transactions:[/] {numberOfTransactions}\n" +
                $"[yellow]Total expenses:[/] [red]{totalExpenses}[/]\n" +
                $"[yellow]Total income:[/] [green]{totalIncome}[/]"
            );
            var panel = new Panel(text)
                         .Border(BoxBorder.Rounded)
                         .Padding(1, 1)
                         .BorderColor(Color.DarkCyan)
                         .Header("[yellow]Summary[/]");
            AnsiConsole.Write(panel);
            Close();
        }
    }
}

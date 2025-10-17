using Spectre.Console;


namespace BudgetTracker
{

    internal class StartMenu
    {
        private BudgetManager _manager; // To make sure the same manager(transaktions) is used everywhere. 
        public string Choice;

        public StartMenu(BudgetManager manager)
        {
            _manager = manager;
        }

        public void Menu()
        {


            bool keepRunning = true; // keeps the menu running

            while (keepRunning)
            {
                Choice = AnsiConsole.Prompt(
                           new SelectionPrompt<string>()
                               .Title("[blue]Choose what you want to do:[/]")
                               .HighlightStyle(new Style(Color.Green))
                               .AddChoices(new[]
                               {
                                    "Add Transaction",
                                    "View All Transactions",
                                    "Delete Transaction",
                                    "View Total Balance",
                                    "Show statistics",
                                    "Exit Program"
                               }));

                switch (Choice)
                {
                    case "Add Transaction":
                        _manager.AddTransaction();
                        Thread.Sleep(1000);
                        Console.Clear();
                        break;

                    case "View All Transactions":
                        _manager.ShowAll();
                        Thread.Sleep(1000);
                        Console.Clear();
                        break;

                    case "Show statistics":
                        _manager.ShowStatistics();
                        Thread.Sleep(1000);
                        Console.Clear();
                        break;

                    case "View Total Balance":
                        _manager.CalculateBalance();
                        Thread.Sleep(1000);
                        Console.Clear();
                        break;

                    case "Delete Transaction":
                        _manager.DeleteTransaction();
                        Thread.Sleep(1000);
                        Console.Clear();
                        break;

                    case "Exit Program":
                        keepRunning = false;
                        AnsiConsole.MarkupLine("[red]Exiting program...[/]");
                        break;
                }

            }
        }
    }
}
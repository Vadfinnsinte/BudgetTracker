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
                               .Title("[blue]Välj ett alternativ:[/]")
                               .HighlightStyle(new Style(Color.Yellow))
                               .AddChoices(new[]
                               {
                        "Add Transaction",
                        "View All Transactions",
                        "View Total Balance",
                        "Delete Transaction",
                        "Exit Program"
                               }));

                switch (Choice)
                {
                    case "Add Transaction":
                        _manager.AddTransaction();
                        Thread.Sleep(2000);
                        Console.Clear();
                        break;

                    case "View All Transactions":
                        _manager.ShowAll();
                        Thread.Sleep(2000);
                        Console.Clear();
                        break;

                    case "View Total Balance":
                        _manager.CalculateBalance();
                        Thread.Sleep(2000);
                        Console.Clear();
                        break;

                    case "Delete Transaction":
                        _manager.DeleteTransaction();
                        Thread.Sleep(2000);
                        Console.Clear();
                        break;

                    case "Exit Program":
                        keepRunning = false;
                        AnsiConsole.MarkupLine("[red]Exeting Program...[/]");
                        break;
                }

            }
        }
    }
}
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
                        "Lägg till transaktion",
                        "Visa alla transaktioner",
                        "Visa total balans",
                        "Ta bort transaktion",
                        "Avsluta programmet"
                               }));

                switch (Choice)
                {
                    case "Lägg till transaktion":
                        _manager.AddTransaction();
                        Thread.Sleep(2000);
                        Console.Clear();
                        break;

                    case "Visa alla transaktioner":
                        _manager.ShowAll();
                        Thread.Sleep(2000);
                        Console.Clear();
                        break;

                    case "Visa total balans":
                        _manager.CalculateBalance();
                        Thread.Sleep(2000);
                        Console.Clear();
                        break;

                    case "Ta bort transaktion":
                        _manager.DeleteTransaction();
                        Thread.Sleep(2000);
                        Console.Clear();
                        break;

                    case "Avsluta programmet":
                        keepRunning = false;
                        AnsiConsole.MarkupLine("[red]Programmet avslutas...[/]");
                        break;
                }

            }
        }
    }
}
using BudgetTracker.bankClasses;
using BudgetTracker.Menu;

namespace BudgetTracker
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BudgetManager manager = new BudgetManager();
            StartMenu startProgram = new StartMenu(manager);

            startProgram.Menu();
        }
    }
}

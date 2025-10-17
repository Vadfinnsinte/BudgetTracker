
using Spectre.Console;
using System.Transactions;

namespace BudgetTracker
{
    internal class Transaction
    {
        public string Description;
        public double Amount;
        public string Category;
        public string Date;

        public void ShowInfo()
        {
            var table = new Table();
            table.AddColumn("Field");
            table.AddColumn("Value");

            table.AddRow("Description", Description);
            table.AddRow("Amount", Amount.ToString());
            table.AddRow("Category", Category);
            table.AddRow("Date", Date);

            var panel = new Panel(table)
            {
                Border = BoxBorder.Rounded,
                Header = new PanelHeader("transaction", Justify.Center),
            };

            AnsiConsole.Write(panel);
        }

    }
}

namespace FinancialTrackerRazorWebApp.Models
{
    public class GetAllDebitsModel
    {
        public string Expense { get; set; }
        public string SubExpense { get; set; }
        public double Amount { get; set; }
        public DateOnly DebitDate { get; set; }
        public string? Description { get; set; }
    }
}

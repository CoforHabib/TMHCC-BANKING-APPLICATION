namespace BankingApp.API.Models
{
    public class Transaction
    {
        public string AccountNo { get; set; }
        public decimal Balance { get; set; }
        public string TransactionType { get; set; }
        public DateTime DateTime { get; set; }
    }
}
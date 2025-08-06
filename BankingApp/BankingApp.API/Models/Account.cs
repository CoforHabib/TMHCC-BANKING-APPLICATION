namespace BankingApp.API.Models
{
    public class Account
    {
        public string AccountNo { get; set; }
        public string Name { get; set; }
        public decimal Balance { get; set; }
        public string Status { get; set; }
    }
}
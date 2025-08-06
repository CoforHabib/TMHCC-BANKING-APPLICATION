namespace BankingApp.API.Models
{
    public class Transfer
    {
        public string FromAcc { get; set; }
        public string ToAcc { get; set; }
        public decimal BalanceTransfer { get; set; }
        public DateTime DateTime { get; set; }
    }
}
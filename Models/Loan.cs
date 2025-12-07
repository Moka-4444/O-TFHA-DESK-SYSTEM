using System;

namespace OtfhaLoanSystem.Models
{
    public class Loan
    {
        public string Id { get; set; } = string.Empty;
        public string FarmerId { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string Status { get; set; } = "Pending";
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }
}

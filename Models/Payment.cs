using System;

namespace OtfhaLoanSystem.Models
{
    public class Payment
    {
        public string Id { get; set; } = string.Empty;
        public string LoanId { get; set; } = string.Empty;
        public string FarmerId { get; set; } = string.Empty; // إضافة معرف المزارع
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public string Status { get; set; } = "Completed";
    }
}

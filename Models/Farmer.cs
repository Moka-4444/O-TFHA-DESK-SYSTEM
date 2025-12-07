namespace OtfhaLoanSystem.Models
{
    public class Farmer
    {
        public string Id { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Region { get; set; } = string.Empty;
        public int CreditScore { get; set; }
        public string ContactInfo { get; set; } = string.Empty;
    }
}

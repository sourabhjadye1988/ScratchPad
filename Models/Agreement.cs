namespace Models
{
    public class Agreement
    {
        public int Id { get; set; }
        public int AssetId { get; set; }
        public Asset Asset { get; set; }
        public DateTime StartDate { get; set; } = DateTime.Today;
        public DateTime EndDate { get; set; } = DateTime.Today;
        public decimal RentAmount { get; set; }
        public decimal DepositAmount { get; set; }
        public decimal CommissionAmount { get; set; }
        public decimal RegistrationTaxesAmount { get; set; }
        public string Description { get; set; }
        public string DocumentName { get; set; }
        public string DocumentContent { get; set; }
        public IEnumerable<Party> Parties { get; set; }
    }
}
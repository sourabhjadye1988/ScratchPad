namespace Models
{
    public class Agreement
    {
        public int Id { get; set; }
        public int AssetId { get; set; }
        public Asset? Asset { get; set; } = new Asset();
        public DateTime? StartDate { get; set; } = DateTime.Today;
        public DateTime? EndDate { get; set; } = DateTime.Today;
        public decimal? RentAmount { get; set; } = 0;
        public decimal? DepositAmount { get; set; } = 0;
        public decimal? CommissionAmount { get; set; } = 0;
        public decimal? RegistrationTaxesAmount { get; set; } = 0; 
        public string? Description { get; set; }
        public string? DocumentName { get; set; }
        public string? DocumentContent { get; set; }
        public int[] PartyIds { get; set; } = Array.Empty<int>();   
        public IEnumerable<Party> Parties { get; set; } = new List<Party>();
    }
}
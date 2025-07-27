namespace Models
{
    public class Asset
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public AssetType Type { get; set; }
        public decimal Valuation { get; set; }
        public DateTime AcquisitionDate { get; set; }
        public string Description { get; set; }
    }
}
namespace WarehouseAppEF.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Article { get; set; } = "";
        public decimal Weight { get; set; }
        public int Quantity { get; set; }
        public int MinStock { get; set; }
        public decimal Price { get; set; }
        public string CertificateCode { get; set; } = "";
        public int? CategoryId { get; set; }
        public int? StatusId { get; set; }
        public virtual Category Category { get; set; }
        public virtual Status Status { get; set; }
    }
}
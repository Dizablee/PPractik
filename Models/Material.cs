using System;

namespace ServiceMaterialsAccounting.Models
{
    public class Material
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public int MinQuantity { get; set; }
        public int? SupplierId { get; set; }
    }
}
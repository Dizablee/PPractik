using System;

namespace ServiceMaterialsAccounting.Models
{
    public class MaterialOperation
    {
        public int Id { get; set; }
        public int MaterialId { get; set; }
        public int? SupplierId { get; set; }
        public string OperationType { get; set; } = string.Empty; // "Приход" или "Расход"
        public int Quantity { get; set; }
        public DateTime Date { get; set; }
        public string Employee { get; set; } = string.Empty;
    }
}
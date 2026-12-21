using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RetailOrdering.API.DTOs.Catalog
{
    public class ProductDTO
    {
        public string ProductName { get; set; } = "";
        public string Size { get; set; } = "";
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public string? ImageUrl { get; set; }
        public bool IsActive { get; set; } = true;
        public int BrandId { get; set; }
        public int CategoryId { get; set; }
        public int PackagingId { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RetailOrdering.API.DTOs.Catalog
{
    public class CategoryDTO
    {
        public string CategoryName { get; set; } = "";
        public bool IsActive { get; set; } = true;
    }
}

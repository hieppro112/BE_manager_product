using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductManagement.Core.DTOs
{
    public class ProductDTO
    {
        public int id { get; set; }
        public string name { get; set; } = string.Empty;
        public DateTime CreatedTime { get; set; }
    }
}

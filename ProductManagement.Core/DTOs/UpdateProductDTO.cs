using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductManagement.Core.DTOs
{
    public class UpdateProductDTO
    {
        public string id { get; set; }
        public string name { get; set; } = string.Empty;
    }
}

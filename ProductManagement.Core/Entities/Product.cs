using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductManagement.Core.Entities
{
    public class Product
    {
        public int ID { get; set; }
        public string name { get; set; }
        public DateTime CreateTime { get; set; }

    }
}

using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WeekTask10._2.Models
{
    internal class Store
    {
        public int StoreId { get; set; }
        [MaxLength(100)]
        [Unicode(true)]
        public string Name { get; set; }
      
        public int SalesId { get; set; }
        //Relation
        public List<Sale> Sales { get; set; }
    }
}

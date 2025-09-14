using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WeekTask10._2.Models
{
    internal class Customer
    {
        public int CustomerId { get; set; }
        [MaxLength(100)]
        [Unicode(true)]
        public string Name { get; set; }
        [MaxLength(80)]
        [Unicode(false)]
        public string Email { get; set; }
        public string CreaditCardNumber { get; set; }

        public int SalesId { get; set; }
        //Relation
        public List<Sale> Sales { get; set; }

    }
}

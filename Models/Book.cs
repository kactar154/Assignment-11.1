using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace Assignment_11._1.Models
{
    public class Book
    {
        [Key]

        public string Isbn { get; set; }
        public string Name { get; set; }

        public string Author { get; set; }
        public string Description { get; set; }

    }
}

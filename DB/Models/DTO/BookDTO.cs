using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DB.Models.DTO
{
    public class BookDTO
    {

        public int Id { get; set; }


        public int SeriesId { get; set; }
        public Series Series { get; set; }



        public string Title { get; set; }
        public DateTime Published { get; set; } 
        public string Status { get; set; } 


        public int AuthorId { get; set; }
        public Author Author { get; set; }


        public double PointGain { get; set; } 
        public double Price { get; set; } 
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DB.Models
{
    public class Book
    {
        public int Id { get; set; }


        public int SeriesId {  get; set; }
        public Series Series { get; set; }



        public string Title { get; set; }
        public DateTime Published {  get; set; }=DateTime.Now;
        public string Status { get; set; } = "Released";//Released,Upcoming


        public int AuthorId { get; set; }
        public Author Author { get; set; }


        public double PointGain { get; set; } = 0.01;
        public double Price { get; set; } = 10;
        //  public Guid DifficultyId { get; set; }
        //   public Difficulty Difficulty { get; set; }
    }
}

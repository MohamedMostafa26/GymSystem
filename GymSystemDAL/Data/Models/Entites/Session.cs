using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystemDAL.Models.Entites
{
    public class Session : BaseEntity
    {
        public string Descreption { get; set; } = null!;

        public int Capacity {  get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public Trainer Trainer { get; set; } = null!;
        public int TeainerId { get; set; }

        public Category Category { get; set; } = null!;
        public int CategoryId {  get; set; }

        public ICollection<Booking > Bookings = new HashSet<Booking>();

    }
}

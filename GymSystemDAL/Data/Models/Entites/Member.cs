using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystemDAL.Models.Entites
{
    public class Member : GymUser
    {
        public string? Photo { get; set; } = null!;

        public HealthRecord HealthRecord { get; set; } = default!;

        public ICollection<Membership> memberships = new HashSet<Membership>();
        public ICollection<Booking> Bookings = new HashSet<Booking>();


    }
}

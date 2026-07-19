using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystemDAL.Models.Entites
{
    public class Plan : BaseEntity
    {

        public string Name { get; set; } = null!;
        public string Descreption { get; set; } = null!;

        public int Duration { get; set; }

        public decimal Price { get; set; }

        public bool IsActive { get; set; }

        public ICollection<Membership> memberships = new HashSet<Membership>();

    }
}

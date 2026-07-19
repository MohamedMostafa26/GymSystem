using GymSystemDAL.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystemDAL.Models.Entites
{
    public class Trainer : GymUser
    {
        public Specialties Specialties { get; set; }

        public DateTime HiringDate { get; set; }

        public ICollection<Session> Sessions= new HashSet<Session>();
    }
}

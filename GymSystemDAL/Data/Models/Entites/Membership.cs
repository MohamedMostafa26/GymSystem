using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystemDAL.Models.Entites
{
    public class Membership : BaseEntity
    {
        public Member Member { get; set; } = null!;

        public int MemberId { get; set; }

        public Plan plan { get; set; } = null!;

        public int planId { get; set; }

        public DateTime EndDate { get; set; }

        [NotMapped]
        public string State => EndDate > DateTime.Now ? "Active" : "Expired";
    }
}

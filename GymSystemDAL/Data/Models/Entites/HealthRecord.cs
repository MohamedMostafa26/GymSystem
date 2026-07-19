using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystemDAL.Models.Entites
{
    public class HealthRecord : BaseEntity
    {
        public decimal Hight { get; set; }
        public decimal Wight { get; set; }
        public string BllodType { get; set; } = default!;
        [MaxLength(200)]
        public string? Note { get; set; }

        public Member Member { get; set; } = null!;
        public int  MemberId { get; set; }
    }
}

using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Models
{
    public class BodyProgress
    {
        [Key]
        public int ProgressID { get; set; }
        public int MemberID { get; set; }
        [ForeignKey("MemberID")]
        public GymMember Member { get; set; }
        public DateTime ProgressDate { get; set; }

        [Precision(5, 2)]
        public decimal Weight { get; set; }
        [Precision(5, 2)]
        public decimal BMI { get; set; }
        [Precision(5, 2)]
        public decimal Fat { get; set; }
        [Precision(5, 2)]
        public decimal Muscle { get; set; }
        public string Notes { get; set; }
    }
}

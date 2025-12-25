using GymManagement.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace GymManagement.Models
{
    public class Attendance
    {
        [Key]
        public int AttendanceID { get; set; }

        [Required]
        public int MemberID { get; set; }

        [ForeignKey(nameof(MemberID))]
        public GymMember Member { get; set; }

        [Required]
        public DateTime CheckIn { get; set; } = DateTime.Now;

        public DateTime? CheckOut { get; set; }
    }
}
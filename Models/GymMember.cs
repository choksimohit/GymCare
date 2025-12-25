using System.ComponentModel.DataAnnotations;

namespace GymManagement.Models
{
    public class GymMember
    {
        [Key]
        public int MemberID { get; set; }
        [Required]
        [StringLength(50)]
        public string FirstName { get; set; }
        [StringLength(50)]
        public string LastName { get; set; }
        public string Gender { get; set; }
        [DataType(DataType.Date)]
        public DateTime? DOB { get; set; }
        [EmailAddress]
        public string Email { get; set; }
        [StringLength(20)]
        public string Phone { get; set; }
        public string Address { get; set; }
        [DataType(DataType.Date)]
        public DateTime JoinDate { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true;
    }
}

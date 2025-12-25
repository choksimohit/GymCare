using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace GymManagement.Models
{
    public class MembershipPlan
    {
        [Key]
        public int PlanID { get; set; }

        [Required(ErrorMessage = "Plan Name is required")]
        [StringLength(100)]
        public string PlanName { get; set; }

        [Required(ErrorMessage = "Duration is required")]
        [Range(1, 60, ErrorMessage = "Duration must be between 1 to 60 months")]
        public int DurationMonths { get; set; }

        [Required(ErrorMessage = "Price is required")]
        [Range(1, 100000, ErrorMessage = "Price must be greater than 0")]
        [Precision(10, 2)]
        public decimal Price { get; set; }

        [StringLength(500)]
        public string Description { get; set; }
    }
}

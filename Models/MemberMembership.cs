using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GymManagement.Models
{
    public class MemberMembership
    {
        public int MemberMembershipID { get; set; }

        [ForeignKey("GymMember")]
        public int MemberID { get; set; }

        [ValidateNever]     //  prevents validation!
        public GymMember? GymMember { get; set; }

        [ForeignKey("MembershipPlan")]
        public int PlanID { get; set; }

        [ValidateNever]     //  prevents validation!
        public MembershipPlan? MembershipPlan { get; set; }

        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }

        [Precision(10, 2)]
        public decimal AmountPaid { get; set; }

        [DataType(DataType.Date)]
        public DateTime PaymentDate { get; set; }
    }
}

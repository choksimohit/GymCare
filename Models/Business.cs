using GymManagement.Models;

public class Business
{
    public int BusinessID { get; set; }
    public string BusinessName { get; set; }
    public string ContactPerson { get; set; }
    public string Address { get; set; }

    // Bridge table
    public ICollection<UserBusiness> UserBusinesses { get; set; }

    // Navigation for business-specific data
    public ICollection<GymMember> Members { get; set; }
    public ICollection<MembershipPlan> Plans { get; set; }
}

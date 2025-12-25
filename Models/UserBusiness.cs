public class UserBusiness
{
    public int UserID { get; set; }
    public User User { get; set; }

    public int BusinessID { get; set; }
    public Business Business { get; set; }

    // Optional permissions in future
    public string Role { get; set; }  // Admin / Trainer / Staff etc.
}

namespace GymManagement.Models.ViewModel
{
    public class DashboardViewModel
    {
        public int TotalMembers { get; set; }
        public int ActiveMembers { get; set; }
        public int ActiveSubscriptions { get; set; }
        public int ExpiringIn7Days { get; set; }
        public int TodayAttendance { get; set; }
        public decimal MonthlyRevenue { get; set; }

        // Optional for charts
        public List<int> MonthlyNewMembers { get; set; }
        public List<string> Months { get; set; }
    }

}

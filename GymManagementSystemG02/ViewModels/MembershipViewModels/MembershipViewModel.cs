namespace GymManagementSystemG02.ViewModels
{
    public class MembershipViewModel
    {
        public int Id { get; set; }
        public string MemberName { get; set; } = null!;
        public string PlanName { get; set; } = null!;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        // Active = running now, Upcoming = starts later, Expired = already ended
        public string Status { get; set; } = null!;

        public string PeriodDisplay => $"{StartDate:dd MMM yyyy} - {EndDate:dd MMM yyyy}";
    }
}

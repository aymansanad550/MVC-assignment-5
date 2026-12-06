namespace GymManagementSystemG02.Entities
{
    public class Member : GymUser
    {
        public DateTime JoinDate { get; set; }

        public ICollection<Membership> Memberships { get; set; } = new List<Membership>();
    }
}

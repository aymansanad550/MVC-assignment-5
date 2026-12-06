namespace GymManagementSystemG02.Entities
{
    public class Member : GymUser
    {
        public DateTime JoinDate { get; set; }
        public string Photo { get; set; }   // spec (Part 03 slide): profile picture of the member

        public ICollection<Membership> Memberships { get; set; } = new List<Membership>();
    }
}

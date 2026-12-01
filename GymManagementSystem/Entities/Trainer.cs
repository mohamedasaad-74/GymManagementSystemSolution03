using GymManagementSystem.Entities.Enums;
using static System.Collections.Specialized.BitVector32;

namespace GymManagementSystem.Entities
{
    public class Trainer : GymUser
    {
        public DateTime HireDate { get; set; }
        public Specialties specialties { get; set; }

        public ICollection<Session> Sessions { get; set; } = new HashSet<Session>();
    }
}

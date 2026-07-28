using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.DAL.Data.Models
{
    public class Member : GymUser
    {
        public string? Photo { get; set; } = default!;
        #region Relationships
        public HealthRecord HealthRecord { get; set; }= default!;
        public ICollection<Membership> Memberships { get; set; } = default!;
        public ICollection<Booking> Bookings { get; set; } = default!;
        public int MemberId { get; set; }
        #endregion

    }
}

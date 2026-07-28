using GymManagementSystem.DAL.Data.Models.Enums;

namespace GymManagementSystem.DAL.Data.Models
{
    public class Plan: BaseEntity
    {
       
        public string Name { get; set; } = null!;
        public string Description { get; set; }= null!;
        public int DurationDays { get; set; }
        public decimal Price { get; set; }
        public bool IsActive { get; set; }
        #region RelationShips
        public ICollection<Membership> Memberships { get; set; } = default!;
        public DateTime CreateAt { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Photo { get; set; }
        public Gender Gender { get; set; }
        #endregion
    }
}

using GymManagementSystem.DAL.Data.Models.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.DAL.Data.Models
{
    public class Trainer : GymUser
    {
        public Specialties Specialties { get; set; }
        #region Relationships
        public ICollection<Session> Sessions { get; set; } = default!;
        public required  string Specialites { get; set; } = default!; 
        #endregion

    }
}

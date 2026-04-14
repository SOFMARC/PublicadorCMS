using System;
using System.Collections.Generic;
using System.Text;

namespace Cabesp.Publicador.Domain.Entities
{
    public class UserRole
    {
        public int UserId { get; set; }
        public int RoleId { get; set; }

        public virtual User User { get; set; }
        public virtual Role Role { get; set; }
    }
}

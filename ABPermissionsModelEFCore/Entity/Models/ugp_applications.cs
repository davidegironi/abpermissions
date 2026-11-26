using System;
using System.Collections.Generic;

#nullable disable

namespace AB.Permissions.Model.Entity.Models
{
    public partial class ugp_applications
    {
        public ugp_applications()
        {
            ugp_modules = new HashSet<ugp_modules>();
        }

        public int applications_id { get; set; }
        public string applications_name { get; set; }

        public virtual ICollection<ugp_modules> ugp_modules { get; set; }
    }
}

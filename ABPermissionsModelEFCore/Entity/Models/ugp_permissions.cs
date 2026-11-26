using System;
using System.Collections.Generic;

#nullable disable

namespace AB.Permissions.Model.Entity.Models
{
    public partial class ugp_permissions
    {
        public ugp_permissions()
        {
            ugp_permissionsmembers = new HashSet<ugp_permissionsmembers>();
        }

        public int permissions_id { get; set; }
        public int modules_id { get; set; }
        public string permissions_name { get; set; }
        public string permissions_description { get; set; }

        public virtual ugp_modules modules { get; set; }
        public virtual ICollection<ugp_permissionsmembers> ugp_permissionsmembers { get; set; }
    }
}

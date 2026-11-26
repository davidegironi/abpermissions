using System;
using System.Collections.Generic;

#nullable disable

namespace AB.Permissions.Model.Entity.Models
{
    public partial class ugp_permissionsmembers
    {
        public int permissionsmembers_id { get; set; }
        public int permissions_id { get; set; }
        public int? users_id { get; set; }
        public int? groups_id { get; set; }
        public byte permissionsmembers_allowdeny { get; set; }
        public string permissionsmembers_notes { get; set; }
        public string permissionsmembers_logusername { get; set; }

        public virtual ugp_permissions permissions { get; set; }
    }
}

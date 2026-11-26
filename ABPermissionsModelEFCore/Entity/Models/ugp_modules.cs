using System;
using System.Collections.Generic;

#nullable disable

namespace AB.Permissions.Model.Entity.Models
{
    public partial class ugp_modules
    {
        public ugp_modules()
        {
            ugp_permissions = new HashSet<ugp_permissions>();
        }

        public int modules_id { get; set; }
        public int applications_id { get; set; }
        public string modules_name { get; set; }

        public virtual ugp_applications applications { get; set; }
        public virtual ICollection<ugp_permissions> ugp_permissions { get; set; }
    }
}

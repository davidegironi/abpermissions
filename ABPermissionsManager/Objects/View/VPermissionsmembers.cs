#region License
// Copyright (c) 2013 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;

namespace AB.Permissions.Manager.Objects.View
{
    class VPermissionsMembers
    {
        public int permissionsmembers_id { get; set; }

        public Nullable<int> users_id { get; set; }
        public Nullable<int> groups_id { get; set; }

        public string type { get; set; }
        public string user { get; set; }
        public string group { get; set; }
    }
}

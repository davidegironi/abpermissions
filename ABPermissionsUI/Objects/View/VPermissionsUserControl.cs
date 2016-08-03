#region License
// Copyright (c) 2013 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

namespace AB.Permissions.UI.Objects.View
{
    public class VPermissionsUserControl
    {
        public int permissions_id { get; set; }

        public string application { get; set; }
        public string module { get; set; }
        public string permission { get; set; }
    }
}

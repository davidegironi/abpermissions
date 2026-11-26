#region License
// Copyright (c) 2014 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using AB.Data.Model;
using System.Linq;
#if NETFRAMEWORK
using AB.Permissions.Model.Entity;
#else
using AB.Permissions.Model.Entity.Models;
#endif

namespace AB.Permissions.Model
{
    public class PermissionsMembersRepository : GenericDataRepository<ugp_permissionsmembers, ABPermissionsModel>
    {
        public PermissionsMembersRepository() : base() { }


        /// <summary>
        /// Check if PermissionsMembers can be added
        /// </summary>
        /// <param name="errors"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        public override bool CanAdd(ref string[] errors, params ugp_permissionsmembers[] items)
        {
            errors = new string[] { };

            bool ret = base.CanAdd(ref errors, items);
            if (!ret)
                return ret;

            foreach (ugp_permissionsmembers item in items)
            {
                if (Any(r => r.permissionsmembers_allowdeny == item.permissionsmembers_allowdeny && r.permissions_id == item.permissions_id && r.groups_id == item.groups_id && r.users_id == item.users_id))
                {
                    ret = false;
                    errors = errors.Concat(new string[] { "Permission member already inserted." }).ToArray();
                }

                if (!ret)
                    break;
            }

            return ret;
        }


        /// <summary>
        /// Update for PermissionsMembers is disabled
        /// </summary>
        /// <param name="errors"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        public override bool CanUpdate(ref string[] errors, params ugp_permissionsmembers[] items)
        {
            return false;
        }

    }
}

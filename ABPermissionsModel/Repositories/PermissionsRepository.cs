#region License
// Copyright (c) 2014 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using AB.Data.Model;
using System.Linq;
using System.Text.RegularExpressions;
#if NETFRAMEWORK
using AB.Permissions.Model.Entity;
#else
using AB.Permissions.Model.Entity.Models;
#endif

namespace AB.Permissions.Model
{
    public class PermissionsRepository : GenericDataRepository<ugp_permissions, ABPermissionsModel>
    {
        public PermissionsRepository() : base() { }


        /// <summary>
        /// Remove Permissions and PermissionsMembers binded
        /// </summary>
        /// <param name="items"></param>
        public override void Remove(params ugp_permissions[] items)
        {
            foreach (ugp_permissions item in items)
            {
                BaseModel.PermissionsMembers.Remove(BaseModel.PermissionsMembers.List(r => r.permissions_id == item.permissions_id).ToArray());
            }

            base.Remove(items);
        }


        /// <summary>
        /// Check if Permissions can be added
        /// </summary>
        /// <param name="errors"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        public override bool CanAdd(ref string[] errors, params ugp_permissions[] items)
        {
            errors = new string[] { };

            bool ret = base.CanAdd(ref errors, items);
            if (!ret)
                return ret;

            foreach (ugp_permissions item in items)
            {

                try
                {
                    if (!Regex.Match(item.permissions_name, @"^[a-zA-Z0-9_\.'-]*$", RegexOptions.IgnoreCase).Success
                        ||
                        (item.permissions_name.Length < 1 || item.permissions_name.Length > 128)
                        )
                    {
                        ret = false;
                        errors = errors.Concat(new string[] { "Name may contain letters (a-z, A-Z), numbers (0-9), dashes (-), underscores (_) and periods (.). It should be 1 to 128 lenght." }).ToArray();
                    }
                }
                catch
                {
                    ret = false;
                    errors = errors.Concat(new string[] { "Name could not be empty." }).ToArray();
                }

                if (ret)
                {
                    if (Any(r => r.modules_id == item.modules_id && r.permissions_name == item.permissions_name))
                    {
                        ret = false;
                        errors = errors.Concat(new string[] { "Permission already inserted." }).ToArray();
                    }
                }

                if (!ret)
                    break;
            }

            return ret;
        }


        /// <summary>
        /// Check if Permissions can be updated
        /// </summary>
        /// <param name="errors"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        public override bool CanUpdate(ref string[] errors, params ugp_permissions[] items)
        {
            errors = new string[] { };

            bool ret = base.CanUpdate(ref errors, items);
            if (!ret)
                return ret;

            foreach (ugp_permissions item in items)
            {

                try
                {
                    if (!Regex.Match(item.permissions_name, @"^[a-zA-Z0-9_\.'-]*$", RegexOptions.IgnoreCase).Success
                        ||
                        (item.permissions_name.Length < 1 || item.permissions_name.Length > 128)
                        )
                    {
                        ret = false;
                        errors = errors.Concat(new string[] { "Name may contain letters (a-z, A-Z), numbers (0-9), dashes (-), underscores (_) and periods (.). It should be 1 to 128 lenght." }).ToArray();
                    }
                }
                catch
                {
                    ret = false;
                    errors = errors.Concat(new string[] { "Name could not be empty." }).ToArray();
                }

                if (ret)
                {
                    if (Any(r => r.permissions_id != item.permissions_id && r.modules_id == item.modules_id && r.permissions_name == item.permissions_name))
                    {
                        ret = false;
                        errors = errors.Concat(new string[] { "Permission already inserted." }).ToArray();
                    }
                }

                if (!ret)
                    break;
            }

            return ret;
        }


        /// <summary>
        /// Check if Permission can be removed
        /// </summary>
        /// <param name="checkForeingKeys"></param>
        /// <param name="excludedForeingKeys"></param>
        /// <param name="errors"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        public override bool CanRemove(bool checkForeingKeys, string[] excludedForeingKeys, ref string[] errors, params ugp_permissions[] items)
        {
            errors = new string[] { };

            //do not check for foreings
            bool ret = base.CanRemove(false, excludedForeingKeys, ref errors, items);
            if (!ret)
                return ret;

            return ret;
        }

    }
}

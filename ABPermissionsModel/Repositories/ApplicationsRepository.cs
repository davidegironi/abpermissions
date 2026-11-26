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
    public class ApplicationsRepository : GenericDataRepository<ugp_applications, ABPermissionsModel>
    {
        public ApplicationsRepository() : base() { }


        /// <summary>
        /// Check if Applications can be added
        /// </summary>
        /// <param name="errors"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        public override bool CanAdd(ref string[] errors, params ugp_applications[] items)
        {
            errors = new string[] { };

            bool ret = base.CanAdd(ref errors, items);
            if (!ret)
                return ret;

            foreach (ugp_applications item in items)
            {
                try
                {
                    if (!Regex.Match(item.applications_name, @"^[a-zA-Z0-9_\.'-]*$", RegexOptions.IgnoreCase).Success
                        ||
                        (item.applications_name.Length < 1 || item.applications_name.Length > 128)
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
                    if (Any(r => r.applications_name == item.applications_name))
                    {
                        ret = false;
                        errors = errors.Concat(new string[] { "Application already inserted." }).ToArray();
                    }
                }

                if (!ret)
                    break;
            }

            return ret;
        }


        /// <summary>
        /// Check if Applications can be updated
        /// </summary>
        /// <param name="errors"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        public override bool CanUpdate(ref string[] errors, params ugp_applications[] items)
        {
            errors = new string[] { };

            bool ret = base.CanUpdate(ref errors, items);
            if (!ret)
                return ret;

            foreach (ugp_applications item in items)
            {
                try
                {
                    if (!Regex.Match(item.applications_name, @"^[a-zA-Z0-9_\.'-]*$", RegexOptions.IgnoreCase).Success
                        ||
                        (item.applications_name.Length < 1 || item.applications_name.Length > 128)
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
                    if (Any(r => r.applications_id != item.applications_id && r.applications_name == item.applications_name))
                    {
                        ret = false;
                        errors = errors.Concat(new string[] { "Application already inserted." }).ToArray();
                    }
                }

                if (!ret)
                    break;
            }

            return ret;
        }

    }
}

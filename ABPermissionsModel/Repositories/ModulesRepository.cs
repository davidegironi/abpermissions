#region License
// Copyright (c) 2014 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using AB.Data.Model;
using AB.Permissions.Model.Entity;

namespace AB.Permissions.Model
{
    public class ModulesRepository : GenericDataRepository<ugp_modules, ABPermissionsModel>
    {
        public ModulesRepository() : base() { }


        /// <summary>
        /// Check if Modules can be added
        /// </summary>
        /// <param name="errors"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        public override bool CanAdd(ref string[] errors, params ugp_modules[] items)
        {
            errors = new string[] { };

            bool ret = base.CanAdd(ref errors, items);
            if (!ret)
                return ret;

            foreach (ugp_modules item in items)
            {
                try
                {
                    if (!Regex.Match(item.modules_name, @"^[a-zA-Z0-9_\.'-]*$", RegexOptions.IgnoreCase).Success
                        ||
                        (item.modules_name.Length < 1 || item.modules_name.Length > 128)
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
                    if (List(r => r.applications_id == item.applications_id && r.modules_name == item.modules_name).Count() > 0)
                    {
                        ret = false;
                        errors = errors.Concat(new string[] { "Module already inserted." }).ToArray();
                    }
                }

                if (!ret)
                    break;
            }

            return ret;
        }


        /// <summary>
        /// Check if Modules can be updated
        /// </summary>
        /// <param name="errors"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        public override bool CanUpdate(ref string[] errors, params ugp_modules[] items)
        {
            errors = new string[] { };

            bool ret = base.CanUpdate(ref errors, items);
            if (!ret)
                return ret;

            foreach (ugp_modules item in items)
            {
                try
                {
                    if (!Regex.Match(item.modules_name, @"^[a-zA-Z0-9_\.'-]*$", RegexOptions.IgnoreCase).Success
                        ||
                        (item.modules_name.Length < 1 || item.modules_name.Length > 128)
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
                    if (List(r => r.modules_id != item.modules_id && r.applications_id == item.applications_id && r.modules_name == item.modules_name).Count() > 0)
                    {
                        ret = false;
                        errors = errors.Concat(new string[] { "Module already inserted." }).ToArray();
                    }
                }

                if (!ret)
                    break;
            }

            return ret;
        }
                
    }
}

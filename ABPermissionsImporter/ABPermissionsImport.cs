#region License
// Copyright (c) 2013 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.IO;
using System.Linq;
using System.Xml.Serialization;
using AB.Permissions.Importer.Objects;
using AB.Permissions.Model;
using AB.Permissions.Model.Entity;
using AB.UsersGroups.Model;
using AB.UsersGroups.Model.Entity;

namespace AB.Permissions.Importer
{
    public class ABPermissionsImport
    {
        /// <summary>
        /// Import Application/Modules/Permissions to DataBase
        /// </summary>
        /// <param name="permissionsimport"></param>
        /// <param name="syncremote"></param>
        /// <param name="addallowall"></param>
        /// <param name="addallowgroups"></param>
        /// <param name="messages"></param>
        internal static void ImportPermissions(PermissionsImportXML permissionsimport, bool syncremote, bool addallowall, string[] addallowgroups, ref string messages)
        {
            ABPermissionsModel permissionsmodel = new ABPermissionsModel(true);

            //search for groups
            ABUsersGroupsModel usersgroupsmodel = new ABUsersGroupsModel(false);
            int[] addallowgroupsids = new int[] { };
            foreach (string groupname in addallowgroups)
            {
                if (!String.IsNullOrEmpty(groupname))
                {
                    ugp_groups group = usersgroupsmodel.Groups.List().Where(r => r.groups_name == groupname).FirstOrDefault();
                    if (group != null)
                    {
                        addallowgroupsids = addallowgroupsids.Concat(new int[] { group.groups_id }).ToArray();
                    }
                    else
                    {
                        messages += "Error: Group \"" + groupname + "\" not found.\n";
                    }
                }
            }

            //try add application
            foreach (PermissionsImportXMLApplications application in permissionsimport.Applications)
            {
                int applications_id = -1;
                if (permissionsmodel.Applications.List(r => r.applications_name == application.Name).Count() > 0)
                {
                    applications_id = permissionsmodel.Applications.List(r => r.applications_name == application.Name).FirstOrDefault().applications_id;
                    messages += "Already inserted: Application \"" + application.Name + "\".\n";
                }
                else
                { 
                    ugp_applications item = new ugp_applications();
                    item.applications_name = application.Name;
                    if (permissionsmodel.Applications.CanAdd(item))
                    {
                        try
                        {
                            permissionsmodel.Applications.Add(item);
                            applications_id = item.applications_id;
                            messages += "Added successful: Application \"" + application.Name + "\".\n";
                        }
                        catch
                        {
                            messages += "Error adding: Application \"" + application.Name + "\".\n";
                        }
                    }
                    else
                    {
                        messages += "Can not add: Application \"" + application.Name + "\".\n";
                    }
                }

                if (applications_id != -1)
                {
                    //try add modules
                    foreach (PermissionsImportXMLModules module in application.Modules)
                    {
                        int modules_id = -1;
                        if (permissionsmodel.Modules.List(r => r.modules_name == module.Name && r.applications_id == applications_id).Count() > 0)
                        {
                            modules_id = permissionsmodel.Modules.List(r => r.modules_name == module.Name && r.applications_id == applications_id).FirstOrDefault().modules_id;
                            messages += "Already inserted: Module \"" + module.Name + "\" for Application \"" + application.Name + "\".\n";
                        }
                        else
                        { 
                            ugp_modules item = new ugp_modules();
                            item.applications_id = applications_id;
                            item.modules_name = module.Name;
                            if (permissionsmodel.Modules.CanAdd(item))
                            {
                                try
                                {
                                    permissionsmodel.Modules.Add(item);
                                    modules_id = item.modules_id;
                                    messages += "Added successful: Module \"" + module.Name + "\" for Application \"" + application.Name + "\".\n";
                                }
                                catch
                                {
                                    messages += "Error adding: Module \"" + module.Name + "\" for Application \"" + application.Name + "\".\n";
                                }
                            }
                            else
                            {
                                messages += "Can not add: Module \"" + module.Name + "\" for Application \"" + application.Name + "\".\n";
                            }                
                        }
                        if (modules_id != -1)
                        {
                            //try add permissions
                            foreach (PermissionsImportXMLPermissions permission in module.Permissions)
                            {
                                int permissions_id = -1;
                                if (permissionsmodel.Permissions.List(r => r.permissions_name == permission.Name && r.modules_id == modules_id).Count() > 0)
                                {
                                    permissions_id = permissionsmodel.Permissions.List(r => r.permissions_name == permission.Name && r.modules_id == modules_id).FirstOrDefault().permissions_id;
                                    messages += "Already inserted: Permission \"" + permission.Name + "\" for Module \"" + module.Name + "\" for Application \"" + application.Name + "\".\n";
                                }
                                else
                                {
                                    ugp_permissions item = new ugp_permissions();
                                    item.modules_id = modules_id;
                                    item.permissions_name = permission.Name;
                                    item.permissions_description = permission.Description;
                                    if (permissionsmodel.Permissions.CanAdd(item))
                                    {
                                        try
                                        {
                                            permissionsmodel.Permissions.Add(item);
                                            permissions_id = item.permissions_id;
                                            messages += "Added successful: Permission \"" + permission.Name + "\" for Module \"" + module.Name + "\" for Application \"" + application.Name + "\".\n";

                                            if(addallowall)
                                            {
                                                ugp_permissionsmembers permissionsmember = new ugp_permissionsmembers()
                                                {
                                                    users_id = null,
                                                    groups_id = null,
                                                    permissions_id = permissions_id,
                                                    permissionsmembers_allowdeny = 1,
                                                    permissionsmembers_logusername = "PermissionImporter",
                                                    permissionsmembers_notes = ""
                                                };
                                                try
                                                {
                                                    permissionsmodel.PermissionsMembers.Add(permissionsmember);
                                                    messages += "Added successful permission: \"Allow all\" to Permission \"" + permission.Name + "\" for Module \"" + module.Name + "\" for Application \"" + application.Name + "\".\n";
                                                }
                                                catch
                                                {
                                                    messages += "Error adding permission: \"Allow all\" to Permission \"" + permission.Name + "\" for Module \"" + module.Name + "\" for Application \"" + application.Name + "\".\n";
                                                }
                                            }

                                            foreach (int groups_id in addallowgroupsids)
                                            {
                                                ugp_permissionsmembers permissionsmember = new ugp_permissionsmembers()
                                                {
                                                    users_id = null,
                                                    groups_id = groups_id,
                                                    permissions_id = permissions_id,
                                                    permissionsmembers_allowdeny = 1,
                                                    permissionsmembers_logusername = "PermissionImporter",
                                                    permissionsmembers_notes = ""
                                                };
                                                try
                                                {
                                                    permissionsmodel.PermissionsMembers.Add(permissionsmember);
                                                    messages += "Added successful permission: Group \"" + groups_id + "\" to Permission \"" + permission.Name + "\" for Module \"" + module.Name + "\" for Application \"" + application.Name + "\".\n";
                                                }
                                                catch
                                                {
                                                    messages += "Error adding permission: Group \"" + groups_id + "\" to Permission \"" + permission.Name + "\" for Module \"" + module.Name + "\" for Application \"" + application.Name + "\".\n";
                                                }
                                            }

                                        }
                                        catch
                                        {
                                            messages += "Error adding: Permission \"" + permission.Name + "\" for Module \"" + module.Name + "\" for Application \"" + application.Name + "\".\n";
                                        }
                                    }
                                    else
                                    {
                                        messages += "Can not add: Permission \"" + permission.Name + "\" for Module \"" + module.Name + "\" for Application \"" + application.Name + "\".\n";
                                    }
                                }
                            }
                            
                            if (syncremote)
                            { 
                                //remove permission not listed
                                foreach (ugp_permissions p in permissionsmodel.Permissions.List(r => r.modules_id == modules_id).ToList())
                                {
                                    if (module.Permissions.Where(r => r.Name == p.permissions_name).Count() <= 0)
                                    {
                                        try
                                        {
                                            permissionsmodel.Permissions.Remove(permissionsmodel.Permissions.List(r => r.permissions_id == p.permissions_id).ToArray());
                                            messages += "Deleted successful: Permission: \"" + p.permissions_name + "\" for Module \"" + module.Name + "\" for Application \"" + application.Name + "\".\n";
                                        }
                                        catch
                                        {
                                            messages += "Error deleting: Permission: \"" + p.permissions_name + "\" for Module \"" + module.Name + "\" for Application \"" + application.Name + "\".\n";
                                        }
                                    }
                                }
                            }
                        }
                    }

                    if (syncremote)
                    {
                        //remove modules not listed
                        foreach (ugp_modules m in permissionsmodel.Modules.List(r => r.applications_id == applications_id).ToList())
                        {
                            if (application.Modules.Where(r => r.Name == m.modules_name).Count() <= 0)
                            {
                                foreach (ugp_permissions p in permissionsmodel.Permissions.List(r => r.modules_id == m.modules_id).ToList())
                                {
                                    try
                                    {
                                        permissionsmodel.Permissions.Remove(permissionsmodel.Permissions.List(r => r.permissions_id == p.permissions_id).ToArray());
                                        messages += "Deleted successful: Permission: \"" + p.permissions_name + "\" for Module \"" + m.modules_name + "\" for Application \"" + application.Name + "\".\n";
                                    }
                                    catch
                                    {
                                        messages += "Error deleting: Permission: \"" + p.permissions_name + "\" for Module \"" + m.modules_name + "\" for Application \"" + application.Name + "\".\n";
                                    }
                                }

                                try
                                {
                                    permissionsmodel.Modules.Remove(permissionsmodel.Modules.List(r => r.modules_id == m.modules_id).ToArray());
                                    messages += "Deleted successful: Module \"" + m.modules_name + "\" for Application \"" + application.Name + "\".\n";
                                }
                                catch
                                {
                                    messages += "Error deleting: Module \"" + m.modules_name + "\" for Application \"" + application.Name + "\".\n";
                                }
                            }
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Import Application/Modules/Permissions to DataBase
        /// </summary>
        /// <param name="filename"></param>
        /// <param name="syncremote"></param>
        /// <param name="addallowall"></param>
        /// <param name="addgroups"></param>
        /// <param name="messages"></param>
        internal static void ImportPermissions(string filename, bool syncremote, bool addallowall, string[] addgroups, ref string messages)
        {
            PermissionsImportXML permissionsimport = new PermissionsImportXML();

            //try read file
            if (!File.Exists(filename))
            {
                Console.WriteLine("Can not find input filename.");
                return;
            }
            else
            {
                //deserialize XML file to object
                string xmlstring = File.ReadAllText(filename);
                XmlSerializer serializer = new XmlSerializer(typeof(PermissionsImportXML));
                try
                {
                    permissionsimport = (PermissionsImportXML)serializer.Deserialize(new StringReader(xmlstring));
                }
                catch
                {
                    Console.WriteLine("Can not import input filename.");
                    return;
                }
            }

            ImportPermissions(permissionsimport, syncremote, addallowall, addgroups, ref messages);
        }

    }
}

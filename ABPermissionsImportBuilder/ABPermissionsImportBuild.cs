#region License
// Copyright (c) 2013 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Xml.Serialization;
using AB.Permissions;
using AB.Permissions.Importer.Objects;

namespace AB.Permissions.Importer
{
    public class ABPermissionsImportBuild
    {
        /// <summary>
        /// Load a PermissionsSchema from an external assembly and output it to a XML format
        /// </summary>
        /// <param name="assemblyFilename"></param>
        /// <param name="assemblyStaticClass"></param>
        /// <param name="loadStaticMethod"></param>
        /// <param name="outputFilename"></param>
        /// <param name="messages"></param>
        internal static void LoadAndOutputPermissions(string assemblyFilename, string assemblyStaticClass, string loadStaticMethod, string outputFilename, ref string messages)
        {
            messages = "";

            if (!File.Exists(Path.GetFullPath(assemblyFilename)))
            {
                messages += "Can not load file \"" + assemblyFilename + "\"\n";
                return;
            }

            //search for method on external assembly
            string assemblyPath = assemblyFilename;
            Assembly assembly = Assembly.LoadFrom(Path.GetFullPath(assemblyPath));
            Type t = assembly.GetType(assemblyStaticClass);
            if (t == null)
            {
                messages += "Can not find Assembly type \"" + assemblyStaticClass + "\"\n";
                return;
            }
            MethodInfo m = t.GetMethod(loadStaticMethod);
            if (m == null)
            {
                messages += "Can not find method \"" + loadStaticMethod + "\"\n";
                return;
            }

            //invoke method to get permission schema
            List<ABPermissionsClient.PermissionsSchema.Permission> permissions = new List<ABPermissionsClient.PermissionsSchema.Permission>();
            try
            {
                permissions = (List<ABPermissionsClient.PermissionsSchema.Permission>)m.Invoke(null, null);
            }
            catch (Exception e)
            {
                messages += "Error running method \"" + loadStaticMethod + "\" on assembly \"" + assemblyFilename + "\"\n\n";
                messages += "StackTrace:\n";
                messages += e.ToString();
                return;
            }

            //load the permission classes
            PermissionsImportXML permissionsImportXML = new PermissionsImportXML();
            try
            {
                List<PermissionsImportXMLApplications> permissionsImportXMLApplications = new List<PermissionsImportXMLApplications>();
                foreach (var groupApplication in permissions.GroupBy(q => q.ApplicationName))
                {
                    PermissionsImportXMLApplications permissionsImportXMLApplication = new PermissionsImportXMLApplications();
                    permissionsImportXMLApplication.Name = groupApplication.Key;

                    List<PermissionsImportXMLModules> permissionsImportXMLModules = new List<PermissionsImportXMLModules>();
                    foreach (var groupModule in groupApplication.GroupBy(q => q.ModuleName))
                    {
                        PermissionsImportXMLModules permissionsImportXMLModule = new PermissionsImportXMLModules();
                        permissionsImportXMLModule.Name = groupModule.Key;

                        List<PermissionsImportXMLPermissions> permissionsImportXMLPermissions = new List<PermissionsImportXMLPermissions>();
                        foreach (var permission in groupModule)
                        {
                            PermissionsImportXMLPermissions permissionsImportXMLPermission = new PermissionsImportXMLPermissions();
                            permissionsImportXMLPermission.Name = permission.PermissionName;
                            permissionsImportXMLPermission.Description = permission.PermissionDescription;
                            permissionsImportXMLPermissions.Add(permissionsImportXMLPermission);

                            messages += "Output Permission \"" + permission.PermissionName + "\" for Module \"" + groupModule.Key + "\" for Application \"" + groupApplication.Key + "\".\n";
                        }

                        permissionsImportXMLModule.Permissions = permissionsImportXMLPermissions;
                        permissionsImportXMLModules.Add(permissionsImportXMLModule);
                    }

                    permissionsImportXMLApplication.Modules = permissionsImportXMLModules;
                    permissionsImportXMLApplications.Add(permissionsImportXMLApplication);
                }

                permissionsImportXML.Applications = permissionsImportXMLApplications;
            }
            catch
            {
                messages += "Error reading permission schema\n";
                return;
            }

            //serialize to file
            try
            {
                //serialize object to xml
                TextWriter textWriter = new StreamWriter(outputFilename);
                XmlSerializer serializer = new XmlSerializer(typeof(PermissionsImportXML));
                serializer.Serialize(textWriter, permissionsImportXML);
                textWriter.ToString();
            }
            catch
            {
                messages += "Error serializing object and writing permissions file\n";
                return;
            }
        }
    }
}

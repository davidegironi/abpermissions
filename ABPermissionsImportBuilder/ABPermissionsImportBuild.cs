#region License
// Copyright (c) 2013 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using AB.Permissions.Importer.Objects;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Xml;
using System.Xml.Serialization;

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
        /// <param name="configFilename"></param>
        /// <param name="messages"></param>
        internal static void LoadAndOutputPermissions(string assemblyFilename, string assemblyStaticClass, string loadStaticMethod, string outputFilename, string configFilename, ref string messages)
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

            //load the redirected assemblies from config file
            if (!String.IsNullOrEmpty(configFilename))
            {
                ExeConfigurationFileMap configMap = new ExeConfigurationFileMap();
                if (File.Exists(configFilename))
                {
                    XmlDocument doc = new XmlDocument();
                    doc.Load(configFilename);
                    XmlNode root = doc.DocumentElement;
                    XmlNamespaceManager assemblyBinding = new XmlNamespaceManager(doc.NameTable);
                    assemblyBinding.AddNamespace("bindings", "urn:schemas-microsoft-com:asm.v1");
                    foreach (XmlNode xdependentAssembly in root.SelectNodes("//bindings:dependentAssembly", assemblyBinding))
                    {
                        string assemblyFolder = Path.GetDirectoryName(Path.GetFullPath(assemblyPath));
                        string shortName = xdependentAssembly["assemblyIdentity"].Attributes["name"].Value;
                        string publicKeyToken = xdependentAssembly["assemblyIdentity"].Attributes["publicKeyToken"].Value;
                        string targetVersion = xdependentAssembly["bindingRedirect"].Attributes["newVersion"].Value;
                        ResolveEventHandler handler = null;
                        handler = (sender, args) =>
                        {
                            AssemblyName requestedAssembly = new AssemblyName(args.Name);
                            if (requestedAssembly.Name != shortName)
                                return null;
                            requestedAssembly.CodeBase = assemblyFolder + "\\" + shortName + ".dll";
                            requestedAssembly.Version = new Version(targetVersion);
                            requestedAssembly.SetPublicKeyToken(new AssemblyName("x, PublicKeyToken=" + publicKeyToken).GetPublicKeyToken());
                            requestedAssembly.CultureInfo = CultureInfo.InvariantCulture;
                            AppDomain.CurrentDomain.AssemblyResolve -= handler;
                            return Assembly.Load(requestedAssembly);
                        };
                        AppDomain.CurrentDomain.AssemblyResolve += handler;
                    }
                }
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

#region License
// Copyright (c) 2013 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using AB.Permissions.Model;
using NDesk.Options;
using System;
using System.Configuration;
using System.Data.Entity.Core.EntityClient;
using System.Data.SqlClient;

namespace AB.Permissions.Importer
{
    class Program
    {
        static void Main(string[] args)
        {
            bool showhelp = false;
            bool syncremote = false;
            bool addallowall = false;
            string addallowgroups = "";
            string filename = "";
            string databasehostname = "";
            string databasenamepermissions = "";
            string databasenameusersgroups = "";
            string databaseusername = "";
            string databasepassword = "";

            var p = new OptionSet() {
                { "f|filename=", "the XML {FILENAME} to import",
                    v => filename = v },
                { "i|dbhostname=", "the database {HOST}",
                    v => databasehostname = v },
                { "e|dbnamepermissions=", "the permissions database {NAME}",
                    v => databasenamepermissions = v },
                { "r|databasenameusersgroups=", "the usersgroups database {NAME}",
                    v => databasenameusersgroups = v },
                { "u|dbusername=", "the database {USERNAME}",
                    v => databaseusername = v },
                { "p|dbpassword=", "the database {PASSWORD}",
                    v => databasepassword = v },
                { "s|syncremote=", "delete database if not in import file",
                    v => syncremote = Boolean.Parse(v) },
                { "a|addallowall=", "add allow all as default permission member",
                    v => addallowall = Boolean.Parse(v) },
                { "g|addallowgroups=", "add allow to groups names as default permission member (use comma separator for multiple)",
                    v => addallowgroups = v },
                { "h|help",  "show help",
                    v => showhelp = v != null }
            };

            try
            {
                p.Parse(args);
            }
            catch (OptionException e)
            {
                Console.WriteLine(System.Reflection.Assembly.GetExecutingAssembly().GetName().Name);
                Console.WriteLine(e.Message);
                Console.WriteLine("Try `--help' for more information.");
                return;
            }

            if (filename == "" || databasehostname == "" || databasenamepermissions == "" || databasenameusersgroups == "" || showhelp)
            {
                Console.WriteLine("Usage: " + System.Reflection.Assembly.GetExecutingAssembly().GetName().Name + " [OPTIONS]");
                Console.WriteLine("Import a XML permissions file.");
                Console.WriteLine();
                Console.WriteLine("Options:");
                p.WriteOptionDescriptions(Console.Out);
                return;
            }
            else
            {
                Console.WriteLine(System.Reflection.Assembly.GetExecutingAssembly().GetName().Name);
                Console.WriteLine("Running...");
                Console.WriteLine();

                Configuration configuration = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);

                //build permissions entityframework connection string and save to configuration file
                SqlConnectionStringBuilder sqlConnectionStringBuilderPermissions = new SqlConnectionStringBuilder();
                sqlConnectionStringBuilderPermissions.DataSource = databasehostname;
                sqlConnectionStringBuilderPermissions.InitialCatalog = databasenamepermissions;
                sqlConnectionStringBuilderPermissions.MultipleActiveResultSets = true;
                sqlConnectionStringBuilderPermissions.PersistSecurityInfo = true;
                sqlConnectionStringBuilderPermissions.ApplicationName = "EntityFramework";
                if (databaseusername != "" && databasepassword != "")
                {
                    sqlConnectionStringBuilderPermissions.Password = databasepassword;
                    sqlConnectionStringBuilderPermissions.UserID = databaseusername;
                }
                EntityConnectionStringBuilder entityConnectionStringBuilderPermissions = new EntityConnectionStringBuilder();
                entityConnectionStringBuilderPermissions.Provider = "System.Data.SqlClient";
                entityConnectionStringBuilderPermissions.ProviderConnectionString = sqlConnectionStringBuilderPermissions.ToString();
                entityConnectionStringBuilderPermissions.Metadata = @"res://*/Entity.Model_permissions.csdl|res://*/Entity.Model_permissions.ssdl|res://*/Entity.Model_permissions.msl";
                ConnectionStringSettings connectionStringSettingsPermissions = new ConnectionStringSettings
                {
                    Name = "permissionsEntities",
                    ConnectionString = entityConnectionStringBuilderPermissions.ToString(),
                    ProviderName = "System.Data.EntityClient"
                };
                ConnectionStringSettings connectionStringPermissions = configuration.ConnectionStrings.ConnectionStrings["permissionsEntities"];
                if (connectionStringPermissions == null)
                    configuration.ConnectionStrings.ConnectionStrings.Add(connectionStringSettingsPermissions);
                else
                {
                    configuration.ConnectionStrings.ConnectionStrings.Remove("permissionsEntities");
                    configuration.ConnectionStrings.ConnectionStrings.Add(connectionStringSettingsPermissions);
                }

                //build usersgroups entityframework connection string and save to configuration file
                SqlConnectionStringBuilder sqlConnectionStringBuilderUsersgroups = new SqlConnectionStringBuilder();
                sqlConnectionStringBuilderUsersgroups.DataSource = databasehostname;
                sqlConnectionStringBuilderUsersgroups.InitialCatalog = databasenameusersgroups;
                sqlConnectionStringBuilderUsersgroups.MultipleActiveResultSets = true;
                sqlConnectionStringBuilderUsersgroups.PersistSecurityInfo = true;
                sqlConnectionStringBuilderUsersgroups.ApplicationName = "EntityFramework";
                if (databaseusername != "" && databasepassword != "")
                {
                    sqlConnectionStringBuilderUsersgroups.Password = databasepassword;
                    sqlConnectionStringBuilderUsersgroups.UserID = databaseusername;
                }
                EntityConnectionStringBuilder entityConnectionStringBuilderUsersgroups = new EntityConnectionStringBuilder();
                entityConnectionStringBuilderUsersgroups.Provider = "System.Data.SqlClient";
                entityConnectionStringBuilderUsersgroups.ProviderConnectionString = sqlConnectionStringBuilderUsersgroups.ToString();
                entityConnectionStringBuilderUsersgroups.Metadata = @"res://*/Entity.Model_usersgroups.csdl|res://*/Entity.Model_usersgroups.ssdl|res://*/Entity.Model_usersgroups.msl";
                ConnectionStringSettings connectionStringSettingsUsersgroups = new ConnectionStringSettings
                {
                    Name = "usersgroupsEntities",
                    ConnectionString = entityConnectionStringBuilderUsersgroups.ToString(),
                    ProviderName = "System.Data.EntityClient"
                };
                ConnectionStringSettings connectionStringUsersgroups = configuration.ConnectionStrings.ConnectionStrings["usersgroupsEntities"];
                if (connectionStringUsersgroups == null)
                    configuration.ConnectionStrings.ConnectionStrings.Add(connectionStringSettingsUsersgroups);
                else
                {
                    configuration.ConnectionStrings.ConnectionStrings.Remove("usersgroupsEntities");
                    configuration.ConnectionStrings.ConnectionStrings.Add(connectionStringSettingsUsersgroups);
                }

                //save configurationfile
                configuration.Save(ConfigurationSaveMode.Modified);
                ConfigurationManager.RefreshSection("connectionStrings");

                ABPermissionsModel permissionsmodel = new ABPermissionsModel(true);
                permissionsmodel.Applications.List();

                string messages = "";
                ABPermissionsImport.ImportPermissions(filename, syncremote, addallowall, addallowgroups.Split(','), ref messages);
                Console.Write(messages);
                if (!String.IsNullOrEmpty(messages))
                    Console.WriteLine();

                //remove temporary created connection string
                configuration.ConnectionStrings.ConnectionStrings.Remove("permissionsEntities");
                configuration.ConnectionStrings.ConnectionStrings.Remove("usersgroupsEntities");
                configuration.Save(ConfigurationSaveMode.Modified);

                Console.WriteLine("Operation completed.");
#if DEBUG
                Console.ReadKey();
#endif
            }
        }
    }
}

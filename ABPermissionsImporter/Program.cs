#region License
// Copyright (c) 2013 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.Configuration;
using System.Data.Entity.Core.EntityClient;
using System.Data.SqlClient;
using AB.Permissions.Model;
using NDesk.Options;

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
            string databasename = "";
            string databaseusername = "";
            string databasepassword = "";

            var p = new OptionSet() {
                { "f|filename=", "the XML {FILENAME} to import",
                    v => filename = v },
                { "i|dbhostname=", "the database {HOST}",
                    v => databasehostname = v },
                { "d|dbname=", "the database {NAME}",
                    v => databasename = v },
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

            if (filename == "" || databasehostname == "" || databasename == "" || showhelp)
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
                //build entityframework connection string and save to configuration file
                SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder();
                sqlConnectionStringBuilder.DataSource = databasehostname;
                sqlConnectionStringBuilder.InitialCatalog = databasename;
                sqlConnectionStringBuilder.MultipleActiveResultSets = true;
                sqlConnectionStringBuilder.PersistSecurityInfo = true;
                sqlConnectionStringBuilder.ApplicationName = "EntityFramework";
                if (databaseusername != "" && databasepassword != "")
                {
                    sqlConnectionStringBuilder.Password = databasepassword;
                    sqlConnectionStringBuilder.UserID = databaseusername;
                }
                EntityConnectionStringBuilder entityConnectionStringBuilder = new EntityConnectionStringBuilder();
                entityConnectionStringBuilder.Provider = "System.Data.SqlClient";
                entityConnectionStringBuilder.ProviderConnectionString = sqlConnectionStringBuilder.ToString();
                entityConnectionStringBuilder.Metadata = @"res://*/Entity.Model_permissions.csdl|res://*/Entity.Model_permissions.ssdl|res://*/Entity.Model_permissions.msl";
                ConnectionStringSettings connectionStringSettings = new ConnectionStringSettings {
                        Name = "permissionsEntities",
                        ConnectionString = entityConnectionStringBuilder.ToString(),
                        ProviderName = "System.Data.EntityClient" };
                Configuration configuration = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
                ConnectionStringSettings connectionString = configuration.ConnectionStrings.ConnectionStrings["permissionsEntities"];
                if (connectionString == null)
                    configuration.ConnectionStrings.ConnectionStrings.Add(connectionStringSettings);
                else
                {
                    configuration.ConnectionStrings.ConnectionStrings.Remove("permissionsEntities");
                    configuration.ConnectionStrings.ConnectionStrings.Add(connectionStringSettings);
                }
                configuration.Save(ConfigurationSaveMode.Modified);
                ConfigurationManager.RefreshSection("connectionStrings");

                //ConfigurationManager.ConnectionStrings.Add(new ConnectionStringSettings("permissionsEntities", entityBuilder.ToString()));
                ABPermissionsModel permissionsmodel = new ABPermissionsModel(true);
                permissionsmodel.Applications.List();

                string messages = "";
                ABPermissionsImport.ImportPermissions(filename, syncremote, addallowall, addallowgroups.Split(','), ref messages);
                Console.Write(messages);

                //remove temporaray created connection string
                configuration.ConnectionStrings.ConnectionStrings.Remove("permissionsEntities");
                configuration.Save(ConfigurationSaveMode.Modified);

                Console.ReadKey();
            }

        }

    }
}

#region License
// Copyright (c) 2013 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using NDesk.Options;
using System;

namespace AB.Permissions.Importer
{
    class Program
    {
        [STAThreadAttribute()]
        static void Main(string[] args)
        {
            bool showhelp = false;
            string outputFilename = "";
            string assemblyFilename = "";
            string assemblyStaticClass = "";
            string loadStaticMethod = "";
            string configFilename = "";

            var p = new OptionSet() {
                { "o|output=", "the XML {FILENAME} to use as output",
                    v => outputFilename = v },
                { "f|assembly=", "the {ASSEMBLY} filename from which import permission schema",
                    v => assemblyFilename = v },
                { "c|class=", "static {CLASS} that contains the {METHOD} to be invoked",
                    v => assemblyStaticClass = v },
                { "m|method=", "static {METHOD} that returns the permission schema",
                    v => loadStaticMethod = v },
                { "g|config=", "{CONFIG} file to load redirected assemblies",
                    v => configFilename = v },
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

            if (outputFilename == "" || assemblyFilename == "" || assemblyStaticClass == "" || loadStaticMethod == "" || showhelp)
            {
                Console.WriteLine("Usage: " + System.Reflection.Assembly.GetExecutingAssembly().GetName().Name + " [OPTIONS]");
                Console.WriteLine("Build a XML permissions file from an Assembly.");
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

                string messages = "";
                ABPermissionsImportBuild.LoadAndOutputPermissions(assemblyFilename, assemblyStaticClass, loadStaticMethod, outputFilename, configFilename, ref messages);
                Console.Write(messages);
                if (!String.IsNullOrEmpty(messages))
                    Console.WriteLine();

                Console.WriteLine("Operation completed.");
#if DEBUG
                Console.ReadKey();
#endif
            }

        }
    }
}

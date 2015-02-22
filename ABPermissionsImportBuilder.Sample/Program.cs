using System;
using System.Collections.Generic;
using AB.Permissions;

namespace AB.Permissions.Importer.Test
{
    class Program
    {
        public static IList<ABPermissionsClient.PermissionsSchema.Permission> GetPermissionsSchema()
        {
            PermissionsClassTest c = new PermissionsClassTest();
            return c.BuildAndGetPermissionsSchema();
        }

        static void Main(string[] args)
        {
            Console.ReadKey();
        }
    }
}

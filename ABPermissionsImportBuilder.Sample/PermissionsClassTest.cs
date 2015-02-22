using System.Collections.Generic;
using System.Linq;
using AB.Permissions;

namespace AB.Permissions.Importer.Test
{
    public class PermissionsClassTest
    {
        public IList<ABPermissionsClient.PermissionsSchema.Permission> BuildAndGetPermissionsSchema()
        {
            ABPermissionsClient p = new ABPermissionsClient();
            
            p.PermissionsCollector.Add(new ABPermissionsClient.PermissionsSchema.Permission("App1", "Module1", "Permission1", ""));
            p.PermissionsCollector.Add(new ABPermissionsClient.PermissionsSchema.Permission("App1", "Module1", "Permission2", ""));
            p.PermissionsCollector.Add(new ABPermissionsClient.PermissionsSchema.Permission("App1", "Module1", "Permission3", ""));
            p.PermissionsCollector.Add(new ABPermissionsClient.PermissionsSchema.Permission("App1", "Module2", "Permission1", ""));
            p.PermissionsCollector.Add(new ABPermissionsClient.PermissionsSchema.Permission("App1", "Module2", "Permission2", ""));
            p.PermissionsCollector.Add(new ABPermissionsClient.PermissionsSchema.Permission("App2", "Module1", "Permission1", ""));
            p.PermissionsCollector.Add(new ABPermissionsClient.PermissionsSchema.Permission("App2", "Module1", "Permission2", ""));

            return p.PermissionsCollector.Get().ToList();
        }
    }
}

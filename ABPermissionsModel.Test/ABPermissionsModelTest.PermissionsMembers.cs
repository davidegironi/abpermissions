using NUnit.Framework;
#if NETFRAMEWORK
using AB.Permissions.Model.Entity;
#else
using AB.Permissions.Model.Entity.Models;
#endif

namespace AB.Permissions.Model.Test
{
    [TestFixture]
    public partial class ABPermissionsModelTest
    {
        [Test]
        public void PermissionsMembers_CanAdd1()
        {
            string applications_name = GetRandomString(8);
            ugp_applications applications = new ugp_applications();
            applications.applications_name = applications_name;
            permissionsmodel.Applications.Add(applications);

            string modules_name = GetRandomString(8);
            ugp_modules modules = new ugp_modules();
            modules.applications_id = applications.applications_id;
            modules.modules_name = modules_name;
            permissionsmodel.Modules.Add(modules);

            string permissions_name = GetRandomString(8);
            ugp_permissions permissions = new ugp_permissions();
            permissions.modules_id = modules.modules_id;
            permissions.permissions_name = permissions_name;
            permissionsmodel.Permissions.Add(permissions);

            ugp_permissionsmembers permissionsmembers = new ugp_permissionsmembers();
            permissionsmembers.permissions_id = permissions.permissions_id;
            permissionsmembers.permissionsmembers_allowdeny = 1;

            Assert.That(permissionsmodel.PermissionsMembers.CanAdd(permissionsmembers), Is.EqualTo(true));

            permissionsmodel.PermissionsMembers.Add(permissionsmembers);

            Assert.That(permissionsmodel.PermissionsMembers.CanAdd(permissionsmembers), Is.EqualTo(false));

            permissionsmodel.PermissionsMembers.Remove(permissionsmembers);

            permissionsmodel.Permissions.Remove(permissions);
            permissionsmodel.Modules.Remove(modules);
            permissionsmodel.Applications.Remove(applications);
        }

        [Test]
        public void PermissionsMembers_CanUpdate1()
        {
            string applications_name = GetRandomString(8);
            ugp_applications applications = new ugp_applications();
            applications.applications_name = applications_name;
            permissionsmodel.Applications.Add(applications);

            string modules_name = GetRandomString(8);
            ugp_modules modules = new ugp_modules();
            modules.applications_id = applications.applications_id;
            modules.modules_name = modules_name;
            permissionsmodel.Modules.Add(modules);

            string permissions_name = GetRandomString(8);
            ugp_permissions permissions = new ugp_permissions();
            permissions.modules_id = modules.modules_id;
            permissions.permissions_name = permissions_name;
            permissionsmodel.Permissions.Add(permissions);

            ugp_permissionsmembers permissionsmembers = new ugp_permissionsmembers();
            permissionsmembers.permissions_id = permissions.permissions_id;
            permissionsmembers.permissionsmembers_allowdeny = 1;
            permissionsmodel.PermissionsMembers.Add(permissionsmembers);

            Assert.That(permissionsmodel.PermissionsMembers.CanUpdate(permissionsmembers), Is.EqualTo(false));

            permissionsmodel.PermissionsMembers.Remove(permissionsmembers);

            permissionsmodel.Permissions.Remove(permissions);
            permissionsmodel.Modules.Remove(modules);
            permissionsmodel.Applications.Remove(applications);
        }

    }
}

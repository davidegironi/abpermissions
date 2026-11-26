#if NETFRAMEWORK
using AB.Permissions.Model.Entity;
#else
using AB.Permissions.Model.Entity.Models;
#endif
using NUnit.Framework;

namespace AB.Permissions.Model.Test
{
    [TestFixture]
    public partial class ABPermissionsModelTest
    {
        [Test]
        public void Permissions_CanAdd1()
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

            Assert.That(permissionsmodel.Permissions.CanAdd(permissions), Is.EqualTo(true));

            permissionsmodel.Modules.Remove(modules);
            permissionsmodel.Applications.Remove(applications);
        }

        [Test]
        public void Permissions_CanAdd2()
        {
            string permissions_name = GetRandomString(8);

            ugp_permissions permissions = new ugp_permissions();
            Assert.That(permissionsmodel.Permissions.CanAdd(permissions), Is.EqualTo(false));
        }

        [Test]
        public void Permissions_CanAdd3()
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

            //invalid name
            ugp_permissions permissions = new ugp_permissions();
            permissions.modules_id = modules.modules_id;
            permissions.permissions_name = "test<";
            Assert.That(permissionsmodel.Permissions.CanAdd(permissions), Is.EqualTo(false));

            permissionsmodel.Modules.Remove(modules);
            permissionsmodel.Applications.Remove(applications);
        }

        [Test]
        public void Permissions_CanAdd4()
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

            Assert.That(permissionsmodel.Permissions.CanAdd(permissions), Is.EqualTo(false));

            permissionsmodel.Permissions.Remove(permissions);
            permissionsmodel.Modules.Remove(modules);
            permissionsmodel.Applications.Remove(applications);
        }

        [Test]
        public void Permissions_CanUpdate1()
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

            string permissions_name2 = GetRandomString(8);
            ugp_permissions permissions2 = new ugp_permissions();
            permissions2.modules_id = modules.modules_id;
            permissions2.permissions_name = permissions_name2;

            permissionsmodel.Permissions.Add(permissions2);

            permissions2.permissions_name = permissions_name;
            Assert.That(permissionsmodel.Permissions.CanUpdate(permissions2), Is.EqualTo(false));

            permissionsmodel.Permissions.Remove(permissionsmodel.Permissions.Find(permissions.permissions_id));
            permissionsmodel.Permissions.Remove(permissionsmodel.Permissions.FirstOrDefault(r => r.permissions_name == permissions_name2));
            permissionsmodel.Modules.Remove(permissionsmodel.Modules.Find(modules.modules_id));
            permissionsmodel.Applications.Remove(permissionsmodel.Applications.Find(applications.applications_id));
        }

        [Test]
        public void Permissions_CanRemove1()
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

            Assert.That(permissionsmodel.Permissions.CanRemove(permissions), Is.EqualTo(true));

            permissionsmodel.PermissionsMembers.Remove(permissionsmembers);

            permissionsmodel.Permissions.Remove(permissions);
            permissionsmodel.Modules.Remove(modules);
            modules = permissionsmodel.Modules.Find(modules.modules_id);
            applications = permissionsmodel.Applications.Find(applications.applications_id);
            permissionsmodel.Applications.Remove(applications);
        }
    }
}

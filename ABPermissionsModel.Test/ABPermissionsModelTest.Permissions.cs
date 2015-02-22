using System;
using System.Linq;
using System.Collections.Generic;
using NUnit.Framework;
using AB.Permissions.Model.Entity;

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

            Assert.IsTrue(permissionsmodel.Permissions.CanAdd(permissions));

            permissionsmodel.Modules.Remove(modules);
            permissionsmodel.Applications.Remove(applications);
        }

        [Test]
        public void Permissions_CanAdd2()
        {
            string permissions_name = GetRandomString(8);

            ugp_permissions permissions = new ugp_permissions();
            Assert.IsFalse(permissionsmodel.Permissions.CanAdd(permissions));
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
            Assert.IsFalse(permissionsmodel.Permissions.CanAdd(permissions));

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

            Assert.IsFalse(permissionsmodel.Permissions.CanAdd(permissions));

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
            Assert.IsFalse(permissionsmodel.Permissions.CanUpdate(permissions2));
            permissions2 = permissionsmodel.Permissions.List(r => r.permissions_name == permissions_name2).FirstOrDefault();

            permissionsmodel.Permissions.Remove(permissions);
            permissionsmodel.Permissions.Remove(permissions2);
            permissionsmodel.Modules.Remove(modules);
            permissionsmodel.Applications.Remove(applications);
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

            Assert.IsTrue(permissionsmodel.Permissions.CanRemove(permissions));

            permissionsmodel.PermissionsMembers.Remove(permissionsmembers);
            
            permissionsmodel.Permissions.Remove(permissions);
            permissionsmodel.Modules.Remove(modules);
            permissionsmodel.Applications.Remove(applications);
        }
    }
}

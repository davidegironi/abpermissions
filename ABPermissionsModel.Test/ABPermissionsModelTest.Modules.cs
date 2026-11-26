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
        public void Modules_CanAdd1()
        {
            string applications_name = GetRandomString(8);
            ugp_applications applications = new ugp_applications();
            applications.applications_name = applications_name;
            permissionsmodel.Applications.Add(applications);

            string modules_name = GetRandomString(8);

            ugp_modules modules = new ugp_modules();
            modules.applications_id = applications.applications_id;
            modules.modules_name = modules_name;

            Assert.That(permissionsmodel.Modules.CanAdd(modules), Is.EqualTo(true));

            permissionsmodel.Applications.Remove(applications);
        }

        [Test]
        public void Modules_CanAdd2()
        {
            string modules_name = GetRandomString(8);

            ugp_modules modules = new ugp_modules();
            Assert.That(permissionsmodel.Modules.CanAdd(modules), Is.EqualTo(false));
        }

        [Test]
        public void Modules_CanAdd3()
        {
            string applications_name = GetRandomString(8);
            ugp_applications applications = new ugp_applications();
            applications.applications_name = applications_name;
            permissionsmodel.Applications.Add(applications);

            //invalid name
            ugp_modules modules = new ugp_modules();
            modules.applications_id = applications.applications_id;
            modules.modules_name = "test<";
            Assert.That(permissionsmodel.Modules.CanAdd(modules), Is.EqualTo(false));

            permissionsmodel.Applications.Remove(applications);
        }

        [Test]
        public void Modules_CanAdd4()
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

            Assert.That(permissionsmodel.Modules.CanAdd(modules), Is.EqualTo(false));

            permissionsmodel.Modules.Remove(modules);
            permissionsmodel.Applications.Remove(applications);
        }

        [Test]
        public void Modules_CanUpdate1()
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

            string modules_name2 = GetRandomString(8);
            ugp_modules modules2 = new ugp_modules();
            modules2.applications_id = applications.applications_id;
            modules2.modules_name = modules_name2;

            permissionsmodel.Modules.Add(modules2);

            modules2.modules_name = modules_name;
            Assert.That(permissionsmodel.Modules.CanUpdate(modules2), Is.EqualTo(false));
            modules2 = permissionsmodel.Modules.FirstOrDefault(r => r.modules_name == modules_name2);

            permissionsmodel.Modules.Remove(modules);
            permissionsmodel.Modules.Remove(modules2);
            permissionsmodel.Applications.Remove(applications);
        }

        [Test]
        public void Modules_CanRemove1()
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

            Assert.That(permissionsmodel.Modules.CanRemove(modules), Is.EqualTo(false));

            permissionsmodel.Permissions.Remove(permissions);

            Assert.That(permissionsmodel.Modules.CanRemove(modules), Is.EqualTo(true));

            modules = permissionsmodel.Modules.Find(modules.modules_id);
            permissionsmodel.Modules.Remove(modules);
            applications = permissionsmodel.Applications.Find(applications.applications_id);
            permissionsmodel.Applications.Remove(applications);
        }
    }
}

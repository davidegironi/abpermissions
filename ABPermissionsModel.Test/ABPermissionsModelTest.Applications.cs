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
        public void Applications_CanAdd1()
        {
            string applications_name = GetRandomString(8);

            ugp_applications applications = new ugp_applications();
            applications.applications_name = applications_name;

            Assert.That(permissionsmodel.Applications.CanAdd(applications), Is.EqualTo(true));
        }

        [Test]
        public void Applications_CanAdd2()
        {
            ugp_applications applications = new ugp_applications();
            Assert.That(permissionsmodel.Applications.CanAdd(applications), Is.EqualTo(false));
        }

        [Test]
        public void Applications_CanAdd3()
        {
            //invalid name
            ugp_applications applications = new ugp_applications();
            applications.applications_name = "test<";
            Assert.That(permissionsmodel.Applications.CanAdd(applications), Is.EqualTo(false));
        }

        [Test]
        public void Applications_CanAdd4()
        {
            string applications_name = GetRandomString(8);

            ugp_applications applications = new ugp_applications();
            applications.applications_name = applications_name;

            permissionsmodel.Applications.Add(applications);

            Assert.That(permissionsmodel.Applications.CanAdd(applications), Is.EqualTo(false));

            permissionsmodel.Applications.Remove(applications);
        }

        [Test]
        public void Applications_CanUpdate1()
        {
            string applications_name = GetRandomString(8);
            ugp_applications applications = new ugp_applications();
            applications.applications_name = applications_name;

            permissionsmodel.Applications.Add(applications);

            string applications_name2 = GetRandomString(8);
            ugp_applications applications2 = new ugp_applications();
            applications2.applications_name = applications_name2;

            permissionsmodel.Applications.Add(applications2);

            applications2.applications_name = applications_name;
            Assert.That(permissionsmodel.Applications.CanUpdate(applications2), Is.EqualTo(false));

            permissionsmodel.Applications.Remove(permissionsmodel.Applications.Find(applications.applications_id));
            permissionsmodel.Applications.Remove(permissionsmodel.Applications.FirstOrDefault(r => r.applications_name == applications_name2));
        }

        [Test]
        public void Applications_CanRemove1()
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

            Assert.That(permissionsmodel.Applications.CanRemove(applications), Is.EqualTo(false));

            permissionsmodel.Modules.Remove(modules);

            Assert.That(permissionsmodel.Applications.CanRemove(applications), Is.EqualTo(true));

            applications = permissionsmodel.Applications.Find(applications.applications_id);
            permissionsmodel.Applications.Remove(applications);
        }
    }
}

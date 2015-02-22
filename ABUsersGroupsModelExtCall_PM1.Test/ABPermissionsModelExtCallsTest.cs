using System;
using AB.Permissions.Model;
using AB.Permissions.Model.Entity;
using AB.UsersGroups.Model;
using AB.UsersGroups.Model.Entity;
using NUnit.Framework;

namespace AB.Data.Model.ExtCall.Test
{
    [TestFixture]
    public class ABPermissionsModelExtCallsTest
    {
        ABPermissionsModel permissionsmodel = null;
        ABUsersGroupsModel usersgroupsmodel = null;

        public ABPermissionsModelExtCallsTest()
        {
            permissionsmodel = new ABPermissionsModel(true);
            usersgroupsmodel = new ABUsersGroupsModel(true);
        }

        [Test]
        public void PermissionsMembers_CanRemove1()
        {
            string users_username = GetRandomString(8);
            string users_displayname = GetRandomString(8);
            string groups_name = GetRandomString(8);

            ugp_users users = new ugp_users();
            users.users_username = users_username;
            users.users_displayname = users_displayname;
            usersgroupsmodel.Users.Add(users);

            ugp_groups groups = new ugp_groups();
            groups.groups_name = groups_name;
            usersgroupsmodel.Groups.Add(groups);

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
            permissionsmembers.groups_id = null;
            permissionsmembers.users_id = users.users_id;
            permissionsmembers.permissionsmembers_allowdeny = 1;

            permissionsmodel.PermissionsMembers.Add(permissionsmembers);

            Assert.IsFalse(usersgroupsmodel.Users.CanRemove(users));

            permissionsmodel.PermissionsMembers.Remove(permissionsmembers);

            Assert.IsTrue(usersgroupsmodel.Users.CanRemove(users));

            ugp_permissionsmembers permissionsmembers2 = new ugp_permissionsmembers();
            permissionsmembers2.permissions_id = permissions.permissions_id;
            permissionsmembers2.groups_id = groups.groups_id;
            permissionsmembers2.users_id = null;
            permissionsmembers2.permissionsmembers_allowdeny = 1;

            permissionsmodel.PermissionsMembers.Add(permissionsmembers2);

            Assert.IsFalse(usersgroupsmodel.Groups.CanRemove(groups));

            permissionsmodel.PermissionsMembers.Remove(permissionsmembers2);

            Assert.IsTrue(usersgroupsmodel.Groups.CanRemove(groups));

            usersgroupsmodel.Users.Remove(users);
            usersgroupsmodel.Groups.Remove(groups);

            permissionsmodel.Permissions.Remove(permissions);
            permissionsmodel.Modules.Remove(modules);
            permissionsmodel.Applications.Remove(applications);
        }

        private string GetRandomString(int length)
        {
            string ret = "";

            string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            char[] stringT = new char[length];
            Random random = new Random((int)System.DateTime.Now.Ticks);
            for (int i = 0; i < stringT.Length; i++)
            {
                stringT[i] = chars[random.Next(chars.Length)];
            }
            ret = new String(stringT);

            return ret;
        }
    }
}

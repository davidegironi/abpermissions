#region License
// Copyright (c) 2013 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using AB.UI.GHF;
using AB.UsersGroups.Model;
using AB.Utils.UI.Helpers;
using System;
using System.Configuration;
using System.Linq;
using System.Windows.Forms;

namespace AB.Permissions.Manager
{
    public partial class FormPermissionsCheck : ABUIGHFForm
    {
        private readonly string _permissionsConnectionString = "";
        private ABUsersGroupsModel usersgroupsmodel = new ABUsersGroupsModel(true);

        public FormPermissionsCheck()
        {
            InitializeComponent();

            Initialize(Program.uighfApplication);

            if (System.Reflection.Assembly.GetEntryAssembly().GetType("AB.StopLoading.ABStopLoading") != null)
                return;

            _permissionsConnectionString = ConfigurationManager.AppSettings["permissionsConnectionString"];
        }

        private void FormPermissionsCheck_Load(object sender, EventArgs e)
        {
            IsBindingSourceLoading = true;

            //load users combobox
            comboBox_users.DataSource = usersgroupsmodel.Users.List().Select(r => new { name = r.users_username + " (" + r.users_id.ToString() + ")", r.users_id }).OrderBy(r => r.name).ToArray();
            comboBox_users.DisplayMember = "name";
            comboBox_users.ValueMember = "users_id";
            comboBox_users.SelectedIndex = -1;

            IsBindingSourceLoading = false;
        }

        private void button_filters_check_Click(object sender, EventArgs e)
        {
            if (comboBox_users.SelectedIndex != -1)
            {
                Cursor.Current = Cursors.WaitCursor;
                int userId = Convert.ToInt32(comboBox_users.SelectedValue);
                abPermissionsUserControl_main.ReloadData(_permissionsConnectionString, userId);
                Cursor.Current = Cursors.Default;
            }
        }

        private void comboBox_users_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            ComboBoxHelper.AutoCompleteOnKeyPress((ComboBox)sender, e);
        }

    }
}

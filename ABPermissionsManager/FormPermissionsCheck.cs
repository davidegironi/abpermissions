#region License
// Copyright (c) 2013 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.Configuration;
using AB.UI.GHF;
using AB.UsersGroups.Model;
using AB.UsersGroups.Model.Entity;
using AB.Utils.UI.Helpers;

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
            //load users combobox
            comboBox_users.Items.Clear();
            foreach (ugp_users a in usersgroupsmodel.Users.List())
            {
                comboBox_users.Items.Add(new ABComboBoxItem(a.users_id.ToString(), a.users_username + " (" + a.users_id.ToString() + ")"));
            }
            comboBox_users.SelectedIndex = -1;
            comboBox_users.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            comboBox_users.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
        }
        
        private void comboBox_users_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox_users.SelectedIndex != -1)
            {
                int userId = Convert.ToInt32(((ABComboBoxItem)comboBox_users.SelectedItem).Id);
                abPermissionsUserControl_main.ReloadData(_permissionsConnectionString, userId);
            }
        }

    }
}

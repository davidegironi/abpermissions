#region License
// Copyright (c) 2014 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using System.Data.SqlClient;
using AB.Permissions.UI.Objects.View;

namespace AB.Permissions.UI
{
    public partial class ABPermissionsUserControl : UserControl
    {
        public ABPermissionsUserControl()
        {
            InitializeComponent();
        }

        private void ABPermissionsUserControl_Load(object sender, EventArgs e)
        {
            //set main sort
            advancedDataGridView_main.SortASC(advancedDataGridView_main.Columns[0]);
            advancedDataGridView_main.SortASC(advancedDataGridView_main.Columns[1]);
            advancedDataGridView_main.SortASC(advancedDataGridView_main.Columns[2]);
        }

        /// <summary>
        /// Filter handler
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void advancedDataGridView_main_FilterStringChanged(object sender, EventArgs e)
        {
            vUserControlPermissionsBindingSource.Filter = advancedDataGridView_main.FilterString;
        }

        /// <summary>
        /// Sorter handler
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void advancedDataGridView_main_SortStringChanged(object sender, EventArgs e)
        {
            vUserControlPermissionsBindingSource.Sort = advancedDataGridView_main.SortString;
        }

        /// <summary>
        /// Get all permissions for selected user
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <param name="userId"></param>
        public void ReloadData(SqlConnection sqlConnection, int userId)
        {
            IEnumerable<VPermissionsUserControl> usercontrolpermissions = Enumerable.Empty<VPermissionsUserControl>();
            
            DataTable usercontrolpermissionsDataTable = new DataTable();
            usercontrolpermissionsDataTable.Columns.Add("permissions_id", typeof(int));
	        usercontrolpermissionsDataTable.Columns.Add("application", typeof(string));
	        usercontrolpermissionsDataTable.Columns.Add("module", typeof(string));
            usercontrolpermissionsDataTable.Columns.Add("permission", typeof(string));

            ABPermissionsClient permissionsclient = new ABPermissionsClient(sqlConnection, userId);

            List<int> applications = permissionsclient.GetApplicationsId().ToList();
            foreach (int applicationId in applications)
            {
                List<int> modules = permissionsclient.GetModulesId(applicationId).ToList();
                foreach (int moduleId in modules)
                {
                    List<string> permissions = permissionsclient.GetUserPermissions(userId, moduleId).ToList();
                    foreach (string permissionName in permissions)
                    {
                        int permissionId = (int)permissionsclient.GetPermissionId(moduleId, permissionName);
                        string applicationName = permissionsclient.GetApplicationName(applicationId);
                        string moduleName = permissionsclient.GetModuleName(moduleId);
                        usercontrolpermissionsDataTable.Rows.Add(permissionId, applicationName, moduleName, permissionName);
                    }
                }
            }

            vUserControlPermissionsBindingSource.DataSource = usercontrolpermissionsDataTable;
        }
        public void ReloadData(string sqlConnectionString, int userId)
        {
            SqlConnection sqlConnection = null;

            try
            {
                sqlConnection = new SqlConnection();
                sqlConnection.ConnectionString = sqlConnectionString;

                sqlConnection.Open();
            }
            catch { }

            ReloadData(sqlConnection, userId);
        }
        
        /// <summary>
        /// Define the ComboBoxItem helper
        /// </summary>
        private class ABComboBoxItem
        {
            public string Id { get; private set; }
            public string Name { get; private set; }

            /// <summary>
            /// ABComboBoxItem constructor
            /// </summary>
            /// <param name="id"></param>
            /// <param name="name"></param>
            public ABComboBoxItem(string id, string name)
            {
                this.Id = id;
                this.Name = name;
            }

            /// <summary>
            /// Return the instance of the Item value as a string
            /// </summary>
            /// <returns></returns>
            public override string ToString()
            {
                if (Name.Length > 70)
                    return Name.Substring(0, 70) + "...";
                else
                    return Name;
            }

            /// <summary>
            /// Select the active item by Id
            /// </summary>
            /// <param name="combobox"></param>
            /// <param name="id"></param>
            public static void SelectItemById(System.Windows.Forms.ComboBox combobox, Nullable<int> id)
            {
                combobox.SelectedIndex = -1;
                foreach (ABComboBoxItem i in combobox.Items)
                {
                    try
                    {
                        if (Convert.ToInt32(i.Id) == id)
                        {
                            combobox.SelectedItem = i;
                            break;
                        }
                    }
                    catch (FormatException) { }
                    catch (OverflowException) { }
                }
            }
        }
    }

}

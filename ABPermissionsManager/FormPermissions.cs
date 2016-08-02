#region License
// Copyright (c) 2013 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using AB.Permissions.Model.Entity;
using AB.Permissions.Model;
using AB.UsersGroups.Model.Entity;
using AB.UsersGroups.Model;
using AB.Permissions.Manager.Objects.View;
using AB.UI.GHF;
using AB.Data.Model.Helpers;
using Zuby.ADGV;

namespace AB.Permissions.Manager
{
    public partial class FormPermissions : ABUIGHFForm
    {
        private TabElement tabElement_tabHome = new TabElement();
        private TabElement tabElement_tabMembers = new TabElement();

        private ABPermissionsModel permissionsmodel = new ABPermissionsModel(true);
        private ABUsersGroupsModel usersgroupsmodel = new ABUsersGroupsModel(true);

        public FormPermissions()
        {
            InitializeComponent();

            Initialize(Program.uighfApplication);

            if (System.Reflection.Assembly.GetEntryAssembly().GetType("AB.StopLoading.ABStopLoading") != null)
                return;
        }

        protected override void InitializeTabElements()
        {
            //set Readonly OnSetEditingMode for Controls
            DisableReadonlyCheckOnSetEditingModeControlCollection.Add(typeof(DataGridView));
            DisableReadonlyCheckOnSetEditingModeControlCollection.Add(typeof(AdvancedDataGridView));

            //set Main BindingSource
            BindingSourceMain = vPermissionsBindingSource;
            GetDataSourceMain = GetDataSource_main;

            //set Main TabControl
            TabControlMain = tabControl_main;

            //set Main Panels
            PanelFiltersMain = panel_filters;
            PanelListMain = panel_list;
            PanelsExtraMain = null;

            //tabHome Element
            tabElement_tabHome.TabPageElement = tabPage_tabHome;
            tabElement_tabHome.ElementItem = new TabElement.TabElementItem()
            {
                PanelData = panel_tabHome_data,
                PanelActions = panel_tabHome_actions,
                PanelUpdates = panel_tabHome_updates,

                ParentBindingSourceList = vPermissionsBindingSource,
                GetParentDataSourceList = GetDataSource_main,

                BindingSourceEdit = ugp_permissionsBindingSource,
                GetDataSourceEdit = GetDataSourceEdit_tabHome,
                AfterSaveAction = AfterSaveAction_tabHome,

                IsConcurrencyHelperEnabled = true,
                GetConcurrencyHelperRecord = GetConcurrencyHelperRecord_tabHome,

                IsConsistencyCheckOnSaveEnabled = true,
                GetEditValues = GetDataSourceEditValues_tabHome,
                AreEditValuesChanged = AreDataSourceEditValuesChanged_tabHome,
                EditValuesViewerParseFieldValuesFunc = null,
                EditValuesViewerParseFieldNameDict = null,

                AddButton = button_tabHome_new,
                IsAddButtonDefaultClickEventAttached = false,
                UpdateButton = button_tabHome_edit,
                RemoveButton = button_tabHome_delete,
                SaveButton = button_tabHome_save,
                CancelButton = button_tabHome_cancel,

                Add = Add_tabHome,
                Update = Update_tabHome,
                Remove = Remove_tabHome
            };

            //tabMembers
            tabElement_tabMembers.TabPageElement = tabPage_tabMembers;
            tabElement_tabMembers.ElementListItem = new TabElement.TabElementListItem()
            {
                PanelFilters = null,
                PanelList = panel_tabMembers_list,

                PanelData = panel_tabMembers_data,
                PanelActions = panel_tabMembers_actions,
                PanelUpdates = panel_tabMembers_updates,

                BindingSourceList = vPermissionsmembersBindingSource,
                GetDataSourceList = GetDataSourceList_tabMembers,

                BindingSourceEdit = ugp_permissionsmembersBindingSource,
                GetDataSourceEdit = GetDataSourceEdit_tabMembers,
                AfterSaveAction = AfterSaveAction_tabMembers,

                IsConcurrencyHelperEnabled = false,

                IsConsistencyCheckOnSaveEnabled = false,

                AddButton = button_tabMembers_new,
                IsAddButtonDefaultClickEventAttached = false,
                RemoveButton = button_tabMembers_delete,
                SaveButton = button_tabMembers_save,
                CancelButton = button_tabMembers_cancel,

                Add = Add_tabMembers,
                Remove = Remove_tabMembers
            };

            TabElements.Add(tabElement_tabHome);
            TabElements.Add(tabElement_tabMembers);
        }

        private void FormPermissions_Load(object sender, EventArgs e)
        {
            //set main sort
            IsBindingSourceLoading = true;
            advancedDataGridView_main.SortASC(advancedDataGridView_main.Columns[1]);
            IsBindingSourceLoading = false;

            IsBindingSourceLoading = true;

            //load applications combobox
            comboBox_search_applications_id.DataSource = permissionsmodel.Applications.List().Select(r => new { name = r.applications_name, r.applications_id }).OrderBy(r => r.name).ToArray();
            comboBox_search_applications_id.DisplayMember = "name";
            comboBox_search_applications_id.ValueMember = "applications_id";
            comboBox_search_applications_id.SelectedIndex = -1;
            
            //load members users combobox
            comboBox_tabMembers_users.DataSource = usersgroupsmodel.Users.List().Select(r => new { name = r.users_username + " - " + r.users_displayname + " (" + r.users_id.ToString() + ")", r.users_id }).OrderBy(r => r.name).ToArray();
            comboBox_tabMembers_users.DisplayMember = "name";
            comboBox_tabMembers_users.ValueMember = "users_id";
            comboBox_tabMembers_users.SelectedIndex = -1;

            //load members groups combobox
            comboBox_tabMembers_groups.DataSource = usersgroupsmodel.Groups.List().Select(r => new { name = r.groups_name + " (" + r.groups_id.ToString() + ")", r.groups_id }).OrderBy(r => r.name).ToArray();
            comboBox_tabMembers_groups.DisplayMember = "name";
            comboBox_tabMembers_groups.ValueMember = "groups_id";
            comboBox_tabMembers_groups.SelectedIndex = -1;

            IsBindingSourceLoading = false;

            comboBox_search_applications_id_SelectedIndexChanged(sender, e);
        }

        private object GetDataSource_main()
        {
            //set sub sort
            IsBindingSourceLoading = true;
            advancedDataGridView_tabMembers_main.CleanFilterAndSort();
            advancedDataGridView_tabMembers_main.SortASC(advancedDataGridView_tabMembers_main.Columns[0]);
            advancedDataGridView_tabMembers_main.SortASC(advancedDataGridView_tabMembers_main.Columns[1]);
            advancedDataGridView_tabMembers_main.SortASC(advancedDataGridView_tabMembers_main.Columns[2]);
            IsBindingSourceLoading = false;

            int modules_id = -1;
            if (comboBox_search_modules_id.SelectedIndex != -1)
                modules_id = Convert.ToInt32(comboBox_search_modules_id.SelectedValue);

            IEnumerable<VPermissions> vPermissions =
                permissionsmodel.Permissions.List(
                r => r.modules_id == modules_id).Select(
                r => new VPermissions
                {
                    permissions_id = r.permissions_id,
                    name = r.permissions_name
                }).ToList();

            return ABDataTableUtils.ToDataTable<VPermissions>(vPermissions);
        }

        /// <summary>
        /// Filter handler
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void advancedDataGridView_main_FilterStringChanged(object sender, EventArgs e)
        {
            vPermissionsBindingSource.Filter = advancedDataGridView_main.FilterString;
        }

        /// <summary>
        /// Sorter handler
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void advancedDataGridView_main_SortStringChanged(object sender, EventArgs e)
        {
            vPermissionsBindingSource.Sort = advancedDataGridView_main.SortString;
        }

        private void comboBox_search_applications_id_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (IsBindingSourceLoading)
                return;

            int applications_id = -1;
            if (comboBox_search_applications_id.SelectedIndex != -1)
                applications_id = Convert.ToInt32(comboBox_search_applications_id.SelectedValue);

            IsBindingSourceLoading = true;

            //load combobox modules_id
            comboBox_search_modules_id.DataSource = permissionsmodel.Modules.List(r => r.applications_id == applications_id).Select(r => new { name = r.modules_name, r.modules_id }).OrderBy(r => r.name).ToArray();
            comboBox_search_modules_id.DisplayMember = "name";
            comboBox_search_modules_id.ValueMember = "modules_id";
            comboBox_search_modules_id.SelectedIndex = -1;

            IsBindingSourceLoading = false;

            comboBox_search_modules_id_SelectedIndexChanged(sender, e);
        }

        private void comboBox_search_modules_id_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (IsBindingSourceLoading)
                return;

            ReloadView();
        }

        
        #region tabHome

        private object GetDataSourceEdit_tabHome()
        {
            return ABUIGHFData.LoadEntityFromCurrentBindingSource<ugp_permissions, ABPermissionsModel>(permissionsmodel.Permissions, vPermissionsBindingSource, new string[] { "permissions_id" });
        }

        private void AfterSaveAction_tabHome(object item)
        {
            ABUIGHFData.SetBindingSourcePosition<ugp_permissions, ABPermissionsModel>(permissionsmodel.Permissions, item, vPermissionsBindingSource);
        }

        private Nullable<ConcurrencyHelperRecord> GetConcurrencyHelperRecord_tabHome(object item)
        {
            return ABUIGHFData.GetConcurrencyHelperRecord<ugp_permissions, ABPermissionsModel>(permissionsmodel.Permissions, item);
        }

        private IDictionary<string, object> GetDataSourceEditValues_tabHome()
        {
            return ABUIGHFData.LoadPropertyValuesFromCurrentBindingSource<ugp_permissions, ABPermissionsModel>(permissionsmodel.Permissions, vPermissionsBindingSource, new string[] { "permissions_id" });
        }

        private bool AreDataSourceEditValuesChanged_tabHome(object item, IDictionary<string, object> values)
        {
            return ABUIGHFData.ArePropertyValuesChanged<ugp_permissions, ABPermissionsModel>(permissionsmodel.Permissions, item, values);
        }

        private void button_tabHome_new_Click(object sender, EventArgs e)
        {
            if (comboBox_search_modules_id.SelectedIndex != -1)
            {
                if (!CheckButtonPermission(ButtonPermission.Add, tabElement_tabHome))
                    return;

                if (AddClick(tabElement_tabHome))
                {
                    ((ugp_permissions)ugp_permissionsBindingSource.Current).modules_id = Convert.ToInt32(comboBox_search_modules_id.SelectedValue);
                }
            }
        }

        private void Add_tabHome(object item)
        {
            ABUIGHFData.Add<ugp_permissions, ABPermissionsModel>(permissionsmodel.Permissions, item);
        }

        private void Update_tabHome(object item)
        {
            ABUIGHFData.Update<ugp_permissions, ABPermissionsModel>(permissionsmodel.Permissions, item);
        }

        private void Remove_tabHome(object item)
        {
            ABUIGHFData.Remove<ugp_permissions, ABPermissionsModel>(permissionsmodel.Permissions, item);
        }

        #endregion


        #region tabMembers

        /// <summary>
        /// Filter handler
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void advancedDataGridView_tabMembers_main_FilterStringChanged(object sender, EventArgs e)
        {
            vPermissionsmembersBindingSource.Filter = advancedDataGridView_tabMembers_main.FilterString;
        }

        /// <summary>
        /// Sorter handler
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void advancedDataGridView_tabMembers_main_SortStringChanged(object sender, EventArgs e)
        {
            vPermissionsmembersBindingSource.Sort = advancedDataGridView_tabMembers_main.SortString;
        }

        private object GetDataSourceList_tabMembers()
        {
            object ret = null;

            int permissions_id = -1;
            if (vPermissionsBindingSource.Current != null)
            {
                permissions_id = (((DataRowView)vPermissionsBindingSource.Current).Row).Field<int>("permissions_id");
            }

            //load datasource
            IEnumerable<VPermissionsMembers> vPermissionsMembers =
                permissionsmodel.PermissionsMembers.List(
                q => q.permissions_id == permissions_id).Select(
                r => new VPermissionsMembers
                {
                    permissionsmembers_id = r.permissionsmembers_id,
                    type = (r.permissionsmembers_allowdeny == 1 ? "ALLOW" :
                                (r.permissionsmembers_allowdeny == 0 ? "DENY" :
                                    "UNKNOWN"
                                )
                           ),
                    users_id = r.users_id,
                    groups_id = r.groups_id,
                    user = "",
                    group = ""
                }).ToList();

            foreach (VPermissionsMembers r in vPermissionsMembers)
            {
                r.user = (r.users_id != null ? (usersgroupsmodel.Users.FirstOrDefault(x => x.users_id == r.users_id) != null ? usersgroupsmodel.Users.FirstOrDefault(x => x.users_id == r.users_id).users_username + " (" + r.users_id + ")" : "/") : "/");
                r.group = (r.groups_id != null ? (usersgroupsmodel.Groups.FirstOrDefault(x => x.groups_id == r.groups_id) != null ? usersgroupsmodel.Groups.FirstOrDefault(x => x.groups_id == r.groups_id).groups_name + " (" + r.groups_id + ")" : "/") : "/");
            }

            ret = ABDataTableUtils.ToDataTable<VPermissionsMembers>(vPermissionsMembers);

            return ret;
        }

        private object GetDataSourceEdit_tabMembers()
        {
            object ret = ABUIGHFData.LoadEntityFromCurrentBindingSource<ugp_permissionsmembers, ABPermissionsModel>(permissionsmodel.PermissionsMembers, vPermissionsmembersBindingSource, new string[] { "permissionsmembers_id" });

            radioButton_tabMembers_all.Checked = true;
            comboBox_tabMembers_groups.SelectedIndex = -1;
            comboBox_tabMembers_users.SelectedIndex = -1;
            radioButton_tabMembers_deny.Checked = true;
            if (ret != null)
            { 
                if(((ugp_permissionsmembers)ret).groups_id != null)
                {
                    radioButton_tabMembers_groups.Checked = true;
                    comboBox_tabMembers_groups.SelectedValue = ((ugp_permissionsmembers)ret).groups_id;
                }
                else if(((ugp_permissionsmembers)ret).users_id != null)
                {
                    radioButton_tabMembers_users.Checked = true;
                    comboBox_tabMembers_users.SelectedValue = ((ugp_permissionsmembers)ret).users_id;
                }
                if(((ugp_permissionsmembers)ret).permissionsmembers_allowdeny == 1)
                {
                    radioButton_tabMembers_allow.Checked = true;
                }
            }

            return ret;
        }

        private void AfterSaveAction_tabMembers(object item)
        {
            ABUIGHFData.SetBindingSourcePosition<ugp_permissionsmembers, ABPermissionsModel>(permissionsmodel.PermissionsMembers, item, vPermissionsmembersBindingSource);
        }

        private void button_tabMembers_new_Click(object sender, EventArgs e)
        {
            if (vPermissionsBindingSource.Current != null)
            {
                if (!CheckButtonPermission(ButtonPermission.Add, tabElement_tabMembers))
                    return;

                if (AddClick(tabElement_tabMembers))
                {
                    ((ugp_permissionsmembers)ugp_permissionsmembersBindingSource.Current).permissions_id = (((DataRowView)vPermissionsBindingSource.Current).Row).Field<int>("permissions_id");
                    ((ugp_permissionsmembers)ugp_permissionsmembersBindingSource.Current).groups_id = null;
                    ((ugp_permissionsmembers)ugp_permissionsmembersBindingSource.Current).users_id = null;
                    ((ugp_permissionsmembers)ugp_permissionsmembersBindingSource.Current).permissionsmembers_allowdeny = 0;
                    ((ugp_permissionsmembers)ugp_permissionsmembersBindingSource.Current).permissionsmembers_logusername = Program.uighfApplication.UserLogin.LogUsername;
                    ugp_permissionsmembersBindingSource.ResetBindings(true);
                    radioButton_tabMembers_all.Checked = true;
                    radioButton_tabMembers_allow.Checked = true;
                    radioButton_tabMembers_all_CheckedChanged(null, null);
                }
            }
        }
        
        private void Add_tabMembers(object item)
        {
            if (radioButton_tabMembers_users.Checked && comboBox_tabMembers_users.SelectedIndex != -1)
            {
                ((ugp_permissionsmembers)item).users_id = Convert.ToInt32(comboBox_tabMembers_users.SelectedValue);
                ((ugp_permissionsmembers)item).groups_id = null;
            }
            else if (radioButton_tabMembers_groups.Checked && comboBox_tabMembers_groups.SelectedIndex != -1)
            {
                ((ugp_permissionsmembers)item).users_id = null;
                ((ugp_permissionsmembers)item).groups_id = Convert.ToInt32(comboBox_tabMembers_groups.SelectedValue);
            }
            if (radioButton_tabMembers_allow.Checked)
                ((ugp_permissionsmembers)item).permissionsmembers_allowdeny = 1;
            else if (radioButton_tabMembers_deny.Checked)
                ((ugp_permissionsmembers)item).permissionsmembers_allowdeny = 0;

            ABUIGHFData.Add<ugp_permissionsmembers, ABPermissionsModel>(permissionsmodel.PermissionsMembers, item);
        }
        
        private void Remove_tabMembers(object item)
        {
            ABUIGHFData.Remove<ugp_permissionsmembers, ABPermissionsModel>(permissionsmodel.PermissionsMembers, item);
        }

        private void radioButton_tabMembers_users_CheckedChanged(object sender, EventArgs e)
        {
            if (tabElement_tabMembers.CurrentEditingMode == EditingMode.C)
            {
                if (radioButton_tabMembers_users.Checked)
                {
                    comboBox_tabMembers_users.Enabled = true;
                    comboBox_tabMembers_groups.Enabled = false;
                }
            }
        }

        private void radioButton_tabMembers_groups_CheckedChanged(object sender, EventArgs e)
        {
            if (tabElement_tabMembers.CurrentEditingMode == EditingMode.C)
            {
                if (radioButton_tabMembers_groups.Checked)
                {
                    comboBox_tabMembers_users.Enabled = false;
                    comboBox_tabMembers_groups.Enabled = true;
                }

            }
        }

        private void radioButton_tabMembers_all_CheckedChanged(object sender, EventArgs e)
        {
            if (tabElement_tabMembers.CurrentEditingMode == EditingMode.C)
            {
                if (radioButton_tabMembers_all.Checked)
                {
                    comboBox_tabMembers_users.Enabled = false;
                    comboBox_tabMembers_groups.Enabled = false;
                }
            }
        }

        #endregion


                
    }
}

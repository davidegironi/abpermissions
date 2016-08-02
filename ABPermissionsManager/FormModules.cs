#region License
// Copyright (c) 2013 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using AB.Permissions.Model.Entity;
using AB.Permissions.Model;
using AB.Permissions.Manager.Objects.View;
using AB.UI.GHF;
using AB.Data.Model.Helpers;
using Zuby.ADGV;

namespace AB.Permissions.Manager
{
    public partial class FormModules : ABUIGHFForm
    {
        private TabElement tabElement_tabHome = new TabElement();

        private ABPermissionsModel permissionsmodel = new ABPermissionsModel(true);

        public FormModules()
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
            BindingSourceMain = vModulesBindingSource;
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

                ParentBindingSourceList = vModulesBindingSource,
                GetParentDataSourceList = GetDataSource_main,

                BindingSourceEdit = ugp_modulesBindingSource,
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

            TabElements.Add(tabElement_tabHome);
        }

        private void FormModules_Load(object sender, EventArgs e)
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

            IsBindingSourceLoading = false;

            ReloadView();
        }

        private object GetDataSource_main()
        {
            int applications_id = -1;
            if (comboBox_search_applications_id.SelectedIndex != -1)
                applications_id = Convert.ToInt32(comboBox_search_applications_id.SelectedValue);

            IEnumerable<VModules> vModules =
                permissionsmodel.Modules.List(
                r => r.applications_id == applications_id).Select(
                r => new VModules
                {
                    modules_id = r.modules_id,
                    name = r.modules_name
                }).ToList();

            return ABDataTableUtils.ToDataTable<VModules>(vModules);
        }

        /// <summary>
        /// Filter handler
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void advancedDataGridView_main_FilterStringChanged(object sender, EventArgs e)
        {
            vModulesBindingSource.Filter = advancedDataGridView_main.FilterString;
        }

        /// <summary>
        /// Sorter handler
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void advancedDataGridView_main_SortStringChanged(object sender, EventArgs e)
        {
            vModulesBindingSource.Sort = advancedDataGridView_main.SortString;
        }

        private void comboBox_search_applications_id_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (IsBindingSourceLoading)
                return;

            ReloadView();
        }

        
        #region tabHome

        private object GetDataSourceEdit_tabHome()
        {
            return ABUIGHFData.LoadEntityFromCurrentBindingSource<ugp_modules, ABPermissionsModel>(permissionsmodel.Modules, vModulesBindingSource, new string[] { "modules_id" });
        }

        private void AfterSaveAction_tabHome(object item)
        {
            ABUIGHFData.SetBindingSourcePosition<ugp_modules, ABPermissionsModel>(permissionsmodel.Modules, item, vModulesBindingSource);
        }

        private Nullable<ConcurrencyHelperRecord> GetConcurrencyHelperRecord_tabHome(object item)
        {
            return ABUIGHFData.GetConcurrencyHelperRecord<ugp_modules, ABPermissionsModel>(permissionsmodel.Modules, item);
        }

        private IDictionary<string, object> GetDataSourceEditValues_tabHome()
        {
            return ABUIGHFData.LoadPropertyValuesFromCurrentBindingSource<ugp_modules, ABPermissionsModel>(permissionsmodel.Modules, vModulesBindingSource, new string[] { "modules_id" });
        }

        private bool AreDataSourceEditValuesChanged_tabHome(object item, IDictionary<string, object> values)
        {
            return ABUIGHFData.ArePropertyValuesChanged<ugp_modules, ABPermissionsModel>(permissionsmodel.Modules, item, values);
        }

        private void button_tabHome_new_Click(object sender, EventArgs e)
        {
            if (comboBox_search_applications_id.SelectedIndex != -1)
            {
                if (!CheckButtonPermission(ButtonPermission.Add, tabElement_tabHome))
                    return;

                if (AddClick(tabElement_tabHome))
                {
                    ((ugp_modules)ugp_modulesBindingSource.Current).applications_id = Convert.ToInt32(comboBox_search_applications_id.SelectedValue);
                }
            }
        }

        private void Add_tabHome(object item)
        {
            ABUIGHFData.Add<ugp_modules, ABPermissionsModel>(permissionsmodel.Modules, item);
        }

        private void Update_tabHome(object item)
        {
            ABUIGHFData.Update<ugp_modules, ABPermissionsModel>(permissionsmodel.Modules, item);
        }

        private void Remove_tabHome(object item)
        {
            ABUIGHFData.Remove<ugp_modules, ABPermissionsModel>(permissionsmodel.Modules, item);
        }

        #endregion
        
    }
}

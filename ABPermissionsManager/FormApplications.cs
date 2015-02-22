#region License
// Copyright (c) 2013 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using AB.Data.Model.Helpers;
using AB.Permissions.Manager.Objects.View;
using AB.Permissions.Model;
using AB.Permissions.Model.Entity;
using AB.UI.GHF;

namespace AB.Permissions.Manager
{
    public partial class FormApplications : ABUIGHFForm
    {
        private TabElement tabElement_tabHome = new TabElement();

        private ABPermissionsModel permissionsmodel = new ABPermissionsModel(true);

        public FormApplications()
        {
            InitializeComponent();

            Initialize(Program.uighfApplication);

            if (!File.Exists(AppDomain.CurrentDomain.SetupInformation.ConfigurationFile))
                return;
        }

        protected override void InitializeTabElements()
        {
            //set sort on View bindingSource
            vApplicationsBindingSource.Sort = "Name";

            //set Readonly OnSetEditingMode for Controls
            DisableReadonlyCheckOnSetEditingModeControlCollection.Add(typeof(DataGridView));

            //set Main BindingSource
            BindingSourceMain = vApplicationsBindingSource;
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

                BindingSourceList = vApplicationsBindingSource,
                GetDataSourceList = GetDataSource_main,

                BindingSourceEdit = ugp_applicationsBindingSource,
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

        private void FormApplications_Load(object sender, EventArgs e)
        {
            ReloadView();
        }

        private object GetDataSource_main()
        {
            IEnumerable<VApplications> vApplications =
                permissionsmodel.Applications.List().Select(
                r => new VApplications
                {
                    applications_id = r.applications_id,
                    name = r.applications_name
                }).ToList();

            return ABDataTableUtils.ToDataTable<VApplications>(vApplications);
        }


        #region filters

        private void UnsetFilter()
        {
            IsBindingSourceLoading = true;
            textBox_filter_applications_id.Text = "";
            textBox_filter_name.Text = "";
            IsBindingSourceLoading = false;
            SetFilter();
        }

        private void SetFilter()
        {
            try
            {
                string filter_s = string.Empty;
                if (textBox_filter_applications_id.Text.CompareTo(string.Empty) != 0)
                {
                    try
                    {
                        int applications_idf = Convert.ToInt32(textBox_filter_applications_id.Text);
                        if (filter_s.CompareTo(string.Empty) != 0)
                            filter_s += " AND ";
                        filter_s +=
                                "applications_id = " + applications_idf;
                    }
                    catch { }
                }
                if (textBox_filter_name.Text.CompareTo(string.Empty) != 0)
                {
                    if (filter_s.CompareTo(string.Empty) != 0)
                        filter_s += " AND ";
                    filter_s +=
                            "name LIKE '%" + textBox_filter_name.Text + "%'";
                }
                vApplicationsBindingSource.Filter = filter_s;
            }
            catch { }
        }

        private void textBox_filter_applications_id_TextChanged(object sender, EventArgs e)
        {
            SetFilter();
        }

        private void textBox_filter_name_TextChanged(object sender, EventArgs e)
        {
            SetFilter();
        }

        #endregion


        #region tabHome

        private object GetDataSourceEdit_tabHome()
        {
            return ABUIGHFData.LoadEntityFromCurrentBindingSource<ugp_applications, ABPermissionsModel>(permissionsmodel.Applications, vApplicationsBindingSource, new string[] { "applications_id" });
        }

        private void AfterSaveAction_tabHome(object item)
        {
            ABUIGHFData.SetBindingSourcePosition<ugp_applications, ABPermissionsModel>(permissionsmodel.Applications, item, vApplicationsBindingSource);
        }

        private Nullable<ConcurrencyHelperRecord> GetConcurrencyHelperRecord_tabHome(object item)
        {
            return ABUIGHFData.GetConcurrencyHelperRecord<ugp_applications, ABPermissionsModel>(permissionsmodel.Applications, item);
        }

        private IDictionary<string, object> GetDataSourceEditValues_tabHome()
        {
            return ABUIGHFData.LoadPropertyValuesFromCurrentBindingSource<ugp_applications, ABPermissionsModel>(permissionsmodel.Applications, vApplicationsBindingSource, new string[] { "applications_id" });
        }

        private bool AreDataSourceEditValuesChanged_tabHome(object item, IDictionary<string, object> values)
        {
            return ABUIGHFData.ArePropertyValuesChanged<ugp_applications, ABPermissionsModel>(permissionsmodel.Applications, item, values);
        }

        private void Add_tabHome(object item)
        {
            ABUIGHFData.Add<ugp_applications, ABPermissionsModel>(permissionsmodel.Applications, item);
        }

        private void Update_tabHome(object item)
        {
            ABUIGHFData.Update<ugp_applications, ABPermissionsModel>(permissionsmodel.Applications, item);
        }

        private void Remove_tabHome(object item)
        {
            ABUIGHFData.Remove<ugp_applications, ABPermissionsModel>(permissionsmodel.Applications, item);
        }

        #endregion

    }
}

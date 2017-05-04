namespace AB.Permissions.Manager
{
    partial class FormModules
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.Label modules_idLabel;
            System.Windows.Forms.Label modules_nameLabel;
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormModules));
            this.modules_nameTextBox = new System.Windows.Forms.TextBox();
            this.ugp_modulesBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.modules_idTextBox = new System.Windows.Forms.TextBox();
            this.button_tabHome_cancel = new System.Windows.Forms.Button();
            this.button_tabHome_save = new System.Windows.Forms.Button();
            this.button_tabHome_delete = new System.Windows.Forms.Button();
            this.button_tabHome_edit = new System.Windows.Forms.Button();
            this.button_tabHome_new = new System.Windows.Forms.Button();
            this.panel_list = new System.Windows.Forms.Panel();
            this.advancedDataGridView_main = new Zuby.ADGV.AdvancedDataGridView();
            this.modulesidDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.vModulesBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.panel_filters = new System.Windows.Forms.Panel();
            this.button_filters_reload = new System.Windows.Forms.Button();
            this.label_search_applications_id = new System.Windows.Forms.Label();
            this.comboBox_search_applications_id = new System.Windows.Forms.ComboBox();
            this.tabControl_main = new System.Windows.Forms.TabControl();
            this.tabPage_tabHome = new System.Windows.Forms.TabPage();
            this.panel_tabHome_updates = new System.Windows.Forms.Panel();
            this.panel_tabHome_data = new System.Windows.Forms.Panel();
            this.panel_tabHome_actions = new System.Windows.Forms.Panel();
            modules_idLabel = new System.Windows.Forms.Label();
            modules_nameLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.ugp_modulesBindingSource)).BeginInit();
            this.panel_list.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.advancedDataGridView_main)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.vModulesBindingSource)).BeginInit();
            this.panel_filters.SuspendLayout();
            this.tabControl_main.SuspendLayout();
            this.tabPage_tabHome.SuspendLayout();
            this.panel_tabHome_updates.SuspendLayout();
            this.panel_tabHome_data.SuspendLayout();
            this.panel_tabHome_actions.SuspendLayout();
            this.SuspendLayout();
            // 
            // modules_idLabel
            // 
            modules_idLabel.AutoSize = true;
            modules_idLabel.Location = new System.Drawing.Point(6, 6);
            modules_idLabel.Name = "modules_idLabel";
            modules_idLabel.Size = new System.Drawing.Size(19, 13);
            modules_idLabel.TabIndex = 2;
            modules_idLabel.Text = "Id:";
            // 
            // modules_nameLabel
            // 
            modules_nameLabel.AutoSize = true;
            modules_nameLabel.Location = new System.Drawing.Point(6, 45);
            modules_nameLabel.Name = "modules_nameLabel";
            modules_nameLabel.Size = new System.Drawing.Size(38, 13);
            modules_nameLabel.TabIndex = 4;
            modules_nameLabel.Text = "Name:";
            // 
            // modules_nameTextBox
            // 
            this.modules_nameTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.ugp_modulesBindingSource, "modules_name", true));
            this.modules_nameTextBox.Location = new System.Drawing.Point(9, 61);
            this.modules_nameTextBox.Name = "modules_nameTextBox";
            this.modules_nameTextBox.Size = new System.Drawing.Size(200, 20);
            this.modules_nameTextBox.TabIndex = 5;
            // 
            // ugp_modulesBindingSource
            // 
            this.ugp_modulesBindingSource.DataSource = typeof(AB.Permissions.Model.Entity.ugp_modules);
            // 
            // modules_idTextBox
            // 
            this.modules_idTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.ugp_modulesBindingSource, "modules_id", true));
            this.modules_idTextBox.Enabled = false;
            this.modules_idTextBox.Location = new System.Drawing.Point(9, 22);
            this.modules_idTextBox.Name = "modules_idTextBox";
            this.modules_idTextBox.ReadOnly = true;
            this.modules_idTextBox.Size = new System.Drawing.Size(80, 20);
            this.modules_idTextBox.TabIndex = 3;
            // 
            // button_tabHome_cancel
            // 
            this.button_tabHome_cancel.Location = new System.Drawing.Point(302, 3);
            this.button_tabHome_cancel.Name = "button_tabHome_cancel";
            this.button_tabHome_cancel.Size = new System.Drawing.Size(75, 23);
            this.button_tabHome_cancel.TabIndex = 1;
            this.button_tabHome_cancel.Text = "Cancel";
            this.button_tabHome_cancel.UseVisualStyleBackColor = true;
            // 
            // button_tabHome_save
            // 
            this.button_tabHome_save.Location = new System.Drawing.Point(221, 4);
            this.button_tabHome_save.Name = "button_tabHome_save";
            this.button_tabHome_save.Size = new System.Drawing.Size(75, 23);
            this.button_tabHome_save.TabIndex = 0;
            this.button_tabHome_save.Text = "Save";
            this.button_tabHome_save.UseVisualStyleBackColor = true;
            // 
            // button_tabHome_delete
            // 
            this.button_tabHome_delete.Location = new System.Drawing.Point(165, 3);
            this.button_tabHome_delete.Name = "button_tabHome_delete";
            this.button_tabHome_delete.Size = new System.Drawing.Size(75, 23);
            this.button_tabHome_delete.TabIndex = 6;
            this.button_tabHome_delete.Text = "Delete";
            this.button_tabHome_delete.UseVisualStyleBackColor = true;
            // 
            // button_tabHome_edit
            // 
            this.button_tabHome_edit.Location = new System.Drawing.Point(84, 3);
            this.button_tabHome_edit.Name = "button_tabHome_edit";
            this.button_tabHome_edit.Size = new System.Drawing.Size(75, 23);
            this.button_tabHome_edit.TabIndex = 5;
            this.button_tabHome_edit.Text = "Edit";
            this.button_tabHome_edit.UseVisualStyleBackColor = true;
            // 
            // button_tabHome_new
            // 
            this.button_tabHome_new.Location = new System.Drawing.Point(3, 3);
            this.button_tabHome_new.Name = "button_tabHome_new";
            this.button_tabHome_new.Size = new System.Drawing.Size(75, 23);
            this.button_tabHome_new.TabIndex = 4;
            this.button_tabHome_new.Text = "New";
            this.button_tabHome_new.UseVisualStyleBackColor = true;
            this.button_tabHome_new.Click += new System.EventHandler(this.button_tabHome_new_Click);
            // 
            // panel_list
            // 
            this.panel_list.Controls.Add(this.advancedDataGridView_main);
            this.panel_list.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel_list.Location = new System.Drawing.Point(0, 83);
            this.panel_list.Name = "panel_list";
            this.panel_list.Size = new System.Drawing.Size(334, 429);
            this.panel_list.TabIndex = 1;
            // 
            // advancedDataGridView_main
            // 
            this.advancedDataGridView_main.AllowUserToAddRows = false;
            this.advancedDataGridView_main.AllowUserToDeleteRows = false;
            this.advancedDataGridView_main.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.advancedDataGridView_main.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.advancedDataGridView_main.AutoGenerateColumns = false;
            this.advancedDataGridView_main.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.advancedDataGridView_main.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.modulesidDataGridViewTextBoxColumn,
            this.nameDataGridViewTextBoxColumn});
            this.advancedDataGridView_main.DataSource = this.vModulesBindingSource;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.advancedDataGridView_main.DefaultCellStyle = dataGridViewCellStyle2;
            this.advancedDataGridView_main.Dock = System.Windows.Forms.DockStyle.Fill;
            this.advancedDataGridView_main.FilterAndSortEnabled = true;
            this.advancedDataGridView_main.Location = new System.Drawing.Point(0, 0);
            this.advancedDataGridView_main.MultiSelect = false;
            this.advancedDataGridView_main.Name = "advancedDataGridView_main";
            this.advancedDataGridView_main.ReadOnly = true;
            this.advancedDataGridView_main.RowHeadersVisible = false;
            this.advancedDataGridView_main.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.advancedDataGridView_main.Size = new System.Drawing.Size(334, 429);
            this.advancedDataGridView_main.TabIndex = 12;
            this.advancedDataGridView_main.SortStringChanged += new System.EventHandler(this.advancedDataGridView_main_SortStringChanged);
            this.advancedDataGridView_main.FilterStringChanged += new System.EventHandler(this.advancedDataGridView_main_FilterStringChanged);
            // 
            // modulesidDataGridViewTextBoxColumn
            // 
            this.modulesidDataGridViewTextBoxColumn.DataPropertyName = "modules_id";
            this.modulesidDataGridViewTextBoxColumn.HeaderText = "Id";
            this.modulesidDataGridViewTextBoxColumn.MinimumWidth = 22;
            this.modulesidDataGridViewTextBoxColumn.Name = "modulesidDataGridViewTextBoxColumn";
            this.modulesidDataGridViewTextBoxColumn.ReadOnly = true;
            this.modulesidDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic;
            this.modulesidDataGridViewTextBoxColumn.Width = 60;
            // 
            // nameDataGridViewTextBoxColumn
            // 
            this.nameDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.nameDataGridViewTextBoxColumn.DataPropertyName = "name";
            this.nameDataGridViewTextBoxColumn.HeaderText = "Name";
            this.nameDataGridViewTextBoxColumn.MinimumWidth = 22;
            this.nameDataGridViewTextBoxColumn.Name = "nameDataGridViewTextBoxColumn";
            this.nameDataGridViewTextBoxColumn.ReadOnly = true;
            this.nameDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic;
            // 
            // vModulesBindingSource
            // 
            this.vModulesBindingSource.DataSource = typeof(AB.Permissions.Manager.Objects.View.VModules);
            // 
            // panel_filters
            // 
            this.panel_filters.Controls.Add(this.button_filters_reload);
            this.panel_filters.Controls.Add(this.label_search_applications_id);
            this.panel_filters.Controls.Add(this.comboBox_search_applications_id);
            this.panel_filters.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel_filters.Location = new System.Drawing.Point(0, 0);
            this.panel_filters.Name = "panel_filters";
            this.panel_filters.Size = new System.Drawing.Size(334, 83);
            this.panel_filters.TabIndex = 6;
            // 
            // button_filters_reload
            // 
            this.button_filters_reload.Location = new System.Drawing.Point(9, 55);
            this.button_filters_reload.Name = "button_filters_reload";
            this.button_filters_reload.Size = new System.Drawing.Size(75, 23);
            this.button_filters_reload.TabIndex = 6;
            this.button_filters_reload.Text = "Reload";
            this.button_filters_reload.UseVisualStyleBackColor = true;
            this.button_filters_reload.Click += new System.EventHandler(this.button_filters_reload_Click);
            // 
            // label_search_applications_id
            // 
            this.label_search_applications_id.AutoSize = true;
            this.label_search_applications_id.Location = new System.Drawing.Point(6, 12);
            this.label_search_applications_id.Name = "label_search_applications_id";
            this.label_search_applications_id.Size = new System.Drawing.Size(59, 13);
            this.label_search_applications_id.TabIndex = 5;
            this.label_search_applications_id.Text = "Application";
            // 
            // comboBox_search_applications_id
            // 
            this.comboBox_search_applications_id.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_search_applications_id.FormattingEnabled = true;
            this.comboBox_search_applications_id.Location = new System.Drawing.Point(9, 28);
            this.comboBox_search_applications_id.Name = "comboBox_search_applications_id";
            this.comboBox_search_applications_id.Size = new System.Drawing.Size(150, 21);
            this.comboBox_search_applications_id.TabIndex = 4;
            this.comboBox_search_applications_id.SelectedIndexChanged += new System.EventHandler(this.comboBox_search_applications_id_SelectedIndexChanged);
            // 
            // tabControl_main
            // 
            this.tabControl_main.Controls.Add(this.tabPage_tabHome);
            this.tabControl_main.Dock = System.Windows.Forms.DockStyle.Right;
            this.tabControl_main.Location = new System.Drawing.Point(334, 0);
            this.tabControl_main.Name = "tabControl_main";
            this.tabControl_main.SelectedIndex = 0;
            this.tabControl_main.Size = new System.Drawing.Size(400, 512);
            this.tabControl_main.TabIndex = 7;
            // 
            // tabPage_tabHome
            // 
            this.tabPage_tabHome.Controls.Add(this.panel_tabHome_updates);
            this.tabPage_tabHome.Controls.Add(this.panel_tabHome_data);
            this.tabPage_tabHome.Controls.Add(this.panel_tabHome_actions);
            this.tabPage_tabHome.Location = new System.Drawing.Point(4, 22);
            this.tabPage_tabHome.Name = "tabPage_tabHome";
            this.tabPage_tabHome.Size = new System.Drawing.Size(392, 486);
            this.tabPage_tabHome.TabIndex = 0;
            this.tabPage_tabHome.Text = "Module";
            this.tabPage_tabHome.UseVisualStyleBackColor = true;
            // 
            // panel_tabHome_updates
            // 
            this.panel_tabHome_updates.Controls.Add(this.button_tabHome_cancel);
            this.panel_tabHome_updates.Controls.Add(this.button_tabHome_save);
            this.panel_tabHome_updates.Location = new System.Drawing.Point(6, 148);
            this.panel_tabHome_updates.Name = "panel_tabHome_updates";
            this.panel_tabHome_updates.Size = new System.Drawing.Size(380, 30);
            this.panel_tabHome_updates.TabIndex = 2;
            // 
            // panel_tabHome_data
            // 
            this.panel_tabHome_data.Controls.Add(modules_idLabel);
            this.panel_tabHome_data.Controls.Add(modules_nameLabel);
            this.panel_tabHome_data.Controls.Add(this.modules_idTextBox);
            this.panel_tabHome_data.Controls.Add(this.modules_nameTextBox);
            this.panel_tabHome_data.Location = new System.Drawing.Point(6, 42);
            this.panel_tabHome_data.Name = "panel_tabHome_data";
            this.panel_tabHome_data.Size = new System.Drawing.Size(380, 100);
            this.panel_tabHome_data.TabIndex = 1;
            // 
            // panel_tabHome_actions
            // 
            this.panel_tabHome_actions.Controls.Add(this.button_tabHome_new);
            this.panel_tabHome_actions.Controls.Add(this.button_tabHome_edit);
            this.panel_tabHome_actions.Controls.Add(this.button_tabHome_delete);
            this.panel_tabHome_actions.Location = new System.Drawing.Point(6, 6);
            this.panel_tabHome_actions.Name = "panel_tabHome_actions";
            this.panel_tabHome_actions.Size = new System.Drawing.Size(380, 30);
            this.panel_tabHome_actions.TabIndex = 0;
            // 
            // FormModules
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(734, 512);
            this.Controls.Add(this.panel_list);
            this.Controls.Add(this.panel_filters);
            this.Controls.Add(this.tabControl_main);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(750, 550);
            this.Name = "FormModules";
            this.Text = "Modules";
            this.Load += new System.EventHandler(this.FormModules_Load);
            ((System.ComponentModel.ISupportInitialize)(this.ugp_modulesBindingSource)).EndInit();
            this.panel_list.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.advancedDataGridView_main)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.vModulesBindingSource)).EndInit();
            this.panel_filters.ResumeLayout(false);
            this.panel_filters.PerformLayout();
            this.tabControl_main.ResumeLayout(false);
            this.tabPage_tabHome.ResumeLayout(false);
            this.panel_tabHome_updates.ResumeLayout(false);
            this.panel_tabHome_data.ResumeLayout(false);
            this.panel_tabHome_data.PerformLayout();
            this.panel_tabHome_actions.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel_list;
        private System.Windows.Forms.Button button_tabHome_cancel;
        private System.Windows.Forms.Button button_tabHome_save;
        private System.Windows.Forms.Button button_tabHome_delete;
        private System.Windows.Forms.Button button_tabHome_edit;
        private System.Windows.Forms.Button button_tabHome_new;
        private System.Windows.Forms.ComboBox comboBox_search_applications_id;
        private System.Windows.Forms.Label label_search_applications_id;
        private System.Windows.Forms.BindingSource vModulesBindingSource;
        private System.Windows.Forms.BindingSource ugp_modulesBindingSource;
        private System.Windows.Forms.TextBox modules_nameTextBox;
        private System.Windows.Forms.TextBox modules_idTextBox;
        private System.Windows.Forms.Panel panel_filters;
        private System.Windows.Forms.TabControl tabControl_main;
        private System.Windows.Forms.TabPage tabPage_tabHome;
        private System.Windows.Forms.Panel panel_tabHome_updates;
        private System.Windows.Forms.Panel panel_tabHome_data;
        private System.Windows.Forms.Panel panel_tabHome_actions;
        private Zuby.ADGV.AdvancedDataGridView advancedDataGridView_main;
        private System.Windows.Forms.Button button_filters_reload;
        private System.Windows.Forms.DataGridViewTextBoxColumn modulesidDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn nameDataGridViewTextBoxColumn;
    }
}
namespace AB.Permissions.Manager
{
    partial class FormApplications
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
            System.Windows.Forms.Label applications_idLabel;
            System.Windows.Forms.Label applications_nameLabel;
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormApplications));
            this.panel_list = new System.Windows.Forms.Panel();
            this.advancedDataGridView_main = new Zuby.ADGV.AdvancedDataGridView();
            this.vApplicationsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.panel_filters = new System.Windows.Forms.Panel();
            this.button_filters_reload = new System.Windows.Forms.Button();
            this.applications_nameTextBox = new System.Windows.Forms.TextBox();
            this.ugp_applicationsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.applications_idTextBox = new System.Windows.Forms.TextBox();
            this.button_tabHome_cancel = new System.Windows.Forms.Button();
            this.button_tabHome_save = new System.Windows.Forms.Button();
            this.button_tabHome_delete = new System.Windows.Forms.Button();
            this.button_tabHome_edit = new System.Windows.Forms.Button();
            this.button_tabHome_new = new System.Windows.Forms.Button();
            this.tabControl_main = new System.Windows.Forms.TabControl();
            this.tabPage_tabHome = new System.Windows.Forms.TabPage();
            this.panel_tabHome_updates = new System.Windows.Forms.Panel();
            this.panel_tabHome_data = new System.Windows.Forms.Panel();
            this.panel_tabHome_actions = new System.Windows.Forms.Panel();
            this.applicationsidDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            applications_idLabel = new System.Windows.Forms.Label();
            applications_nameLabel = new System.Windows.Forms.Label();
            this.panel_list.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.advancedDataGridView_main)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.vApplicationsBindingSource)).BeginInit();
            this.panel_filters.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ugp_applicationsBindingSource)).BeginInit();
            this.tabControl_main.SuspendLayout();
            this.tabPage_tabHome.SuspendLayout();
            this.panel_tabHome_updates.SuspendLayout();
            this.panel_tabHome_data.SuspendLayout();
            this.panel_tabHome_actions.SuspendLayout();
            this.SuspendLayout();
            // 
            // applications_idLabel
            // 
            applications_idLabel.AutoSize = true;
            applications_idLabel.Location = new System.Drawing.Point(6, 6);
            applications_idLabel.Name = "applications_idLabel";
            applications_idLabel.Size = new System.Drawing.Size(19, 13);
            applications_idLabel.TabIndex = 2;
            applications_idLabel.Text = "Id:";
            // 
            // applications_nameLabel
            // 
            applications_nameLabel.AutoSize = true;
            applications_nameLabel.Location = new System.Drawing.Point(6, 45);
            applications_nameLabel.Name = "applications_nameLabel";
            applications_nameLabel.Size = new System.Drawing.Size(38, 13);
            applications_nameLabel.TabIndex = 4;
            applications_nameLabel.Text = "Name:";
            // 
            // panel_list
            // 
            this.panel_list.Controls.Add(this.advancedDataGridView_main);
            this.panel_list.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel_list.Location = new System.Drawing.Point(0, 40);
            this.panel_list.Name = "panel_list";
            this.panel_list.Size = new System.Drawing.Size(334, 472);
            this.panel_list.TabIndex = 0;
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
            this.applicationsidDataGridViewTextBoxColumn,
            this.nameDataGridViewTextBoxColumn});
            this.advancedDataGridView_main.DataSource = this.vApplicationsBindingSource;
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
            this.advancedDataGridView_main.Size = new System.Drawing.Size(334, 472);
            this.advancedDataGridView_main.TabIndex = 11;
            this.advancedDataGridView_main.SortStringChanged += new System.EventHandler(this.advancedDataGridView_main_SortStringChanged);
            this.advancedDataGridView_main.FilterStringChanged += new System.EventHandler(this.advancedDataGridView_main_FilterStringChanged);
            // 
            // vApplicationsBindingSource
            // 
            this.vApplicationsBindingSource.DataSource = typeof(AB.Permissions.Manager.Objects.View.VApplications);
            // 
            // panel_filters
            // 
            this.panel_filters.Controls.Add(this.button_filters_reload);
            this.panel_filters.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel_filters.Location = new System.Drawing.Point(0, 0);
            this.panel_filters.Name = "panel_filters";
            this.panel_filters.Size = new System.Drawing.Size(334, 40);
            this.panel_filters.TabIndex = 2;
            // 
            // button_filters_reload
            // 
            this.button_filters_reload.Location = new System.Drawing.Point(12, 11);
            this.button_filters_reload.Name = "button_filters_reload";
            this.button_filters_reload.Size = new System.Drawing.Size(75, 23);
            this.button_filters_reload.TabIndex = 2;
            this.button_filters_reload.Text = "Reload";
            this.button_filters_reload.UseVisualStyleBackColor = true;
            this.button_filters_reload.Click += new System.EventHandler(this.button_filters_reload_Click);
            // 
            // applications_nameTextBox
            // 
            this.applications_nameTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.ugp_applicationsBindingSource, "applications_name", true));
            this.applications_nameTextBox.Location = new System.Drawing.Point(9, 61);
            this.applications_nameTextBox.Name = "applications_nameTextBox";
            this.applications_nameTextBox.Size = new System.Drawing.Size(200, 20);
            this.applications_nameTextBox.TabIndex = 5;
            // 
            // ugp_applicationsBindingSource
            // 
            this.ugp_applicationsBindingSource.DataSource = typeof(AB.Permissions.Model.Entity.ugp_applications);
            // 
            // applications_idTextBox
            // 
            this.applications_idTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.ugp_applicationsBindingSource, "applications_id", true));
            this.applications_idTextBox.Enabled = false;
            this.applications_idTextBox.Location = new System.Drawing.Point(9, 22);
            this.applications_idTextBox.Name = "applications_idTextBox";
            this.applications_idTextBox.ReadOnly = true;
            this.applications_idTextBox.Size = new System.Drawing.Size(80, 20);
            this.applications_idTextBox.TabIndex = 3;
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
            this.button_tabHome_save.Location = new System.Drawing.Point(221, 3);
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
            this.button_tabHome_delete.TabIndex = 2;
            this.button_tabHome_delete.Text = "Delete";
            this.button_tabHome_delete.UseVisualStyleBackColor = true;
            // 
            // button_tabHome_edit
            // 
            this.button_tabHome_edit.Location = new System.Drawing.Point(84, 3);
            this.button_tabHome_edit.Name = "button_tabHome_edit";
            this.button_tabHome_edit.Size = new System.Drawing.Size(75, 23);
            this.button_tabHome_edit.TabIndex = 1;
            this.button_tabHome_edit.Text = "Edit";
            this.button_tabHome_edit.UseVisualStyleBackColor = true;
            // 
            // button_tabHome_new
            // 
            this.button_tabHome_new.Location = new System.Drawing.Point(3, 3);
            this.button_tabHome_new.Name = "button_tabHome_new";
            this.button_tabHome_new.Size = new System.Drawing.Size(75, 23);
            this.button_tabHome_new.TabIndex = 0;
            this.button_tabHome_new.Text = "New";
            this.button_tabHome_new.UseVisualStyleBackColor = true;
            // 
            // tabControl_main
            // 
            this.tabControl_main.Controls.Add(this.tabPage_tabHome);
            this.tabControl_main.Dock = System.Windows.Forms.DockStyle.Right;
            this.tabControl_main.Location = new System.Drawing.Point(334, 0);
            this.tabControl_main.Name = "tabControl_main";
            this.tabControl_main.SelectedIndex = 0;
            this.tabControl_main.Size = new System.Drawing.Size(400, 512);
            this.tabControl_main.TabIndex = 6;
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
            this.tabPage_tabHome.Text = "Application";
            this.tabPage_tabHome.UseVisualStyleBackColor = true;
            // 
            // panel_tabHome_updates
            // 
            this.panel_tabHome_updates.Controls.Add(this.button_tabHome_save);
            this.panel_tabHome_updates.Controls.Add(this.button_tabHome_cancel);
            this.panel_tabHome_updates.Location = new System.Drawing.Point(6, 135);
            this.panel_tabHome_updates.Name = "panel_tabHome_updates";
            this.panel_tabHome_updates.Size = new System.Drawing.Size(380, 30);
            this.panel_tabHome_updates.TabIndex = 2;
            // 
            // panel_tabHome_data
            // 
            this.panel_tabHome_data.Controls.Add(applications_idLabel);
            this.panel_tabHome_data.Controls.Add(applications_nameLabel);
            this.panel_tabHome_data.Controls.Add(this.applications_idTextBox);
            this.panel_tabHome_data.Controls.Add(this.applications_nameTextBox);
            this.panel_tabHome_data.Location = new System.Drawing.Point(6, 42);
            this.panel_tabHome_data.Name = "panel_tabHome_data";
            this.panel_tabHome_data.Size = new System.Drawing.Size(380, 87);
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
            // applicationsidDataGridViewTextBoxColumn
            // 
            this.applicationsidDataGridViewTextBoxColumn.DataPropertyName = "applications_id";
            this.applicationsidDataGridViewTextBoxColumn.HeaderText = "Id";
            this.applicationsidDataGridViewTextBoxColumn.MinimumWidth = 22;
            this.applicationsidDataGridViewTextBoxColumn.Name = "applicationsidDataGridViewTextBoxColumn";
            this.applicationsidDataGridViewTextBoxColumn.ReadOnly = true;
            this.applicationsidDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic;
            this.applicationsidDataGridViewTextBoxColumn.Width = 60;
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
            // FormApplications
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(734, 512);
            this.Controls.Add(this.panel_list);
            this.Controls.Add(this.panel_filters);
            this.Controls.Add(this.tabControl_main);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(750, 550);
            this.Name = "FormApplications";
            this.Text = "Applications";
            this.Load += new System.EventHandler(this.FormApplications_Load);
            this.panel_list.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.advancedDataGridView_main)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.vApplicationsBindingSource)).EndInit();
            this.panel_filters.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.ugp_applicationsBindingSource)).EndInit();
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
        private System.Windows.Forms.Button button_tabHome_delete;
        private System.Windows.Forms.Button button_tabHome_edit;
        private System.Windows.Forms.Button button_tabHome_new;
        private System.Windows.Forms.Button button_tabHome_cancel;
        private System.Windows.Forms.Button button_tabHome_save;
        private System.Windows.Forms.BindingSource vApplicationsBindingSource;
        private System.Windows.Forms.TextBox applications_nameTextBox;
        private System.Windows.Forms.BindingSource ugp_applicationsBindingSource;
        private System.Windows.Forms.TextBox applications_idTextBox;
        private System.Windows.Forms.Panel panel_filters;
        private System.Windows.Forms.TabControl tabControl_main;
        private System.Windows.Forms.TabPage tabPage_tabHome;
        private System.Windows.Forms.Panel panel_tabHome_updates;
        private System.Windows.Forms.Panel panel_tabHome_data;
        private System.Windows.Forms.Panel panel_tabHome_actions;
        private Zuby.ADGV.AdvancedDataGridView advancedDataGridView_main;
        private System.Windows.Forms.Button button_filters_reload;
        private System.Windows.Forms.DataGridViewTextBoxColumn applicationsidDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn nameDataGridViewTextBoxColumn;
    }
}
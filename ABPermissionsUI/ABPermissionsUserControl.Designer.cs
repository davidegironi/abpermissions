namespace AB.Permissions.UI
{
    partial class ABPermissionsUserControl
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dataGridView_main = new System.Windows.Forms.DataGridView();
            this.panel1 = new System.Windows.Forms.Panel();
            this.textBox_filter_permission = new System.Windows.Forms.TextBox();
            this.textBox_filter_module = new System.Windows.Forms.TextBox();
            this.textBox_filter_application = new System.Windows.Forms.TextBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.vUserControlPermissionsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.applicationDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.moduleDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.permissionDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.permissionsidDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_main)).BeginInit();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.vUserControlPermissionsBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView_main
            // 
            this.dataGridView_main.AllowUserToAddRows = false;
            this.dataGridView_main.AllowUserToDeleteRows = false;
            this.dataGridView_main.AllowUserToResizeColumns = false;
            this.dataGridView_main.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dataGridView_main.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView_main.AutoGenerateColumns = false;
            this.dataGridView_main.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_main.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.applicationDataGridViewTextBoxColumn,
            this.moduleDataGridViewTextBoxColumn,
            this.permissionDataGridViewTextBoxColumn,
            this.permissionsidDataGridViewTextBoxColumn});
            this.dataGridView_main.DataSource = this.vUserControlPermissionsBindingSource;
            this.dataGridView_main.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView_main.Location = new System.Drawing.Point(0, 0);
            this.dataGridView_main.MultiSelect = false;
            this.dataGridView_main.Name = "dataGridView_main";
            this.dataGridView_main.ReadOnly = true;
            this.dataGridView_main.RowHeadersVisible = false;
            this.dataGridView_main.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView_main.Size = new System.Drawing.Size(800, 574);
            this.dataGridView_main.TabIndex = 0;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.textBox_filter_permission);
            this.panel1.Controls.Add(this.textBox_filter_module);
            this.panel1.Controls.Add(this.textBox_filter_application);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(800, 26);
            this.panel1.TabIndex = 1;
            // 
            // textBox_filter_permission
            // 
            this.textBox_filter_permission.Location = new System.Drawing.Point(200, 3);
            this.textBox_filter_permission.Name = "textBox_filter_permission";
            this.textBox_filter_permission.Size = new System.Drawing.Size(100, 20);
            this.textBox_filter_permission.TabIndex = 2;
            this.textBox_filter_permission.TextChanged += new System.EventHandler(this.textBox_filter_permission_TextChanged);
            // 
            // textBox_filter_module
            // 
            this.textBox_filter_module.Location = new System.Drawing.Point(100, 3);
            this.textBox_filter_module.Name = "textBox_filter_module";
            this.textBox_filter_module.Size = new System.Drawing.Size(94, 20);
            this.textBox_filter_module.TabIndex = 1;
            this.textBox_filter_module.TextChanged += new System.EventHandler(this.textBox_filter_module_TextChanged);
            // 
            // textBox_filter_application
            // 
            this.textBox_filter_application.Location = new System.Drawing.Point(2, 3);
            this.textBox_filter_application.Name = "textBox_filter_application";
            this.textBox_filter_application.Size = new System.Drawing.Size(92, 20);
            this.textBox_filter_application.TabIndex = 0;
            this.textBox_filter_application.TextChanged += new System.EventHandler(this.textBox_filter_application_TextChanged);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.dataGridView_main);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(0, 26);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(800, 574);
            this.panel2.TabIndex = 2;
            // 
            // vUserControlPermissionsBindingSource
            // 
            this.vUserControlPermissionsBindingSource.DataSource = typeof(AB.Permissions.UI.Objects.View.VPermissionsUserControl);
            // 
            // applicationDataGridViewTextBoxColumn
            // 
            this.applicationDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.applicationDataGridViewTextBoxColumn.DataPropertyName = "application";
            this.applicationDataGridViewTextBoxColumn.HeaderText = "Application";
            this.applicationDataGridViewTextBoxColumn.Name = "applicationDataGridViewTextBoxColumn";
            this.applicationDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // moduleDataGridViewTextBoxColumn
            // 
            this.moduleDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.moduleDataGridViewTextBoxColumn.DataPropertyName = "module";
            this.moduleDataGridViewTextBoxColumn.HeaderText = "Module";
            this.moduleDataGridViewTextBoxColumn.Name = "moduleDataGridViewTextBoxColumn";
            this.moduleDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // permissionDataGridViewTextBoxColumn
            // 
            this.permissionDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.permissionDataGridViewTextBoxColumn.DataPropertyName = "permission";
            this.permissionDataGridViewTextBoxColumn.HeaderText = "Permission";
            this.permissionDataGridViewTextBoxColumn.Name = "permissionDataGridViewTextBoxColumn";
            this.permissionDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // permissionsidDataGridViewTextBoxColumn
            // 
            this.permissionsidDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.permissionsidDataGridViewTextBoxColumn.DataPropertyName = "permissions_id";
            this.permissionsidDataGridViewTextBoxColumn.HeaderText = "PermissionId";
            this.permissionsidDataGridViewTextBoxColumn.Name = "permissionsidDataGridViewTextBoxColumn";
            this.permissionsidDataGridViewTextBoxColumn.ReadOnly = true;
            this.permissionsidDataGridViewTextBoxColumn.Width = 80;
            // 
            // ABPermissionsUserControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "ABPermissionsUserControl";
            this.Size = new System.Drawing.Size(800, 600);
            this.Load += new System.EventHandler(this.ABPermissionsUserControl_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_main)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.vUserControlPermissionsBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView_main;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.TextBox textBox_filter_permission;
        private System.Windows.Forms.TextBox textBox_filter_module;
        private System.Windows.Forms.TextBox textBox_filter_application;
        private System.Windows.Forms.DataGridViewTextBoxColumn applicationDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn moduleDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn permissionDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn permissionsidDataGridViewTextBoxColumn;
        private System.Windows.Forms.BindingSource vUserControlPermissionsBindingSource;
    }
}

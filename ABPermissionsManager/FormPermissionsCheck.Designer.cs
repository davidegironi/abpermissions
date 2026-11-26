using AB.Permissions.UI;

namespace AB.Permissions.Manager
{
    partial class FormPermissionsCheck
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormPermissionsCheck));
            this.abPermissionsUserControl_main = new AB.Permissions.UI.ABPermissionsUserControl();
            this.panel_filters = new System.Windows.Forms.Panel();
            this.button_filters_check = new System.Windows.Forms.Button();
            this.label_users = new System.Windows.Forms.Label();
            this.comboBox_users = new System.Windows.Forms.ComboBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel_filters.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // abPermissionsUserControl_main
            // 
            this.abPermissionsUserControl_main.Dock = System.Windows.Forms.DockStyle.Fill;
            this.abPermissionsUserControl_main.Location = new System.Drawing.Point(0, 0);
            this.abPermissionsUserControl_main.Name = "abPermissionsUserControl_main";
            this.abPermissionsUserControl_main.Size = new System.Drawing.Size(734, 450);
            this.abPermissionsUserControl_main.TabIndex = 0;
            // 
            // panel_filters
            // 
            this.panel_filters.Controls.Add(this.button_filters_check);
            this.panel_filters.Controls.Add(this.label_users);
            this.panel_filters.Controls.Add(this.comboBox_users);
            this.panel_filters.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel_filters.Location = new System.Drawing.Point(0, 0);
            this.panel_filters.Name = "panel_filters";
            this.panel_filters.Size = new System.Drawing.Size(734, 62);
            this.panel_filters.TabIndex = 1;
            // 
            // button_filters_check
            // 
            this.button_filters_check.Location = new System.Drawing.Point(12, 34);
            this.button_filters_check.Name = "button_filters_check";
            this.button_filters_check.Size = new System.Drawing.Size(75, 23);
            this.button_filters_check.TabIndex = 11;
            this.button_filters_check.Text = "Check";
            this.button_filters_check.UseVisualStyleBackColor = true;
            this.button_filters_check.Click += new System.EventHandler(this.button_filters_check_Click);
            // 
            // label_users
            // 
            this.label_users.AutoSize = true;
            this.label_users.Location = new System.Drawing.Point(6, 9);
            this.label_users.Name = "label_users";
            this.label_users.Size = new System.Drawing.Size(77, 13);
            this.label_users.TabIndex = 1;
            this.label_users.Text = "User selection:";
            // 
            // comboBox_users
            // 
            this.comboBox_users.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
            this.comboBox_users.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.comboBox_users.FormattingEnabled = true;
            this.comboBox_users.Location = new System.Drawing.Point(101, 6);
            this.comboBox_users.Name = "comboBox_users";
            this.comboBox_users.Size = new System.Drawing.Size(450, 21);
            this.comboBox_users.TabIndex = 0;
            this.comboBox_users.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.comboBox_users_KeyPress);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.abPermissionsUserControl_main);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(0, 62);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(734, 450);
            this.panel2.TabIndex = 2;
            // 
            // FormPermissionsCheck
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(734, 512);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel_filters);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(750, 550);
            this.Name = "FormPermissionsCheck";
            this.Text = "Permissions Check";
            this.Load += new System.EventHandler(this.FormPermissionsCheck_Load);
            this.panel_filters.ResumeLayout(false);
            this.panel_filters.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private ABPermissionsUserControl abPermissionsUserControl_main;
        private System.Windows.Forms.Panel panel_filters;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label_users;
        private System.Windows.Forms.ComboBox comboBox_users;
        private System.Windows.Forms.Button button_filters_check;
    }
}
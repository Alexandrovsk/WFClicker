namespace WFClicker
{
    partial class f_journal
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
            this.b_status = new System.Windows.Forms.Button();
            this.cb_journal = new System.Windows.Forms.ComboBox();
            this.l_group = new System.Windows.Forms.Label();
            this.p_hide = new System.Windows.Forms.Panel();
            this.b_excel = new System.Windows.Forms.Button();
            this.lv_journal = new System.Windows.Forms.ListView();
            this.l_inf = new System.Windows.Forms.Label();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.p_hide.SuspendLayout();
            this.SuspendLayout();
            // 
            // b_status
            // 
            this.b_status.BackColor = System.Drawing.SystemColors.ControlDark;
            this.b_status.Dock = System.Windows.Forms.DockStyle.Right;
            this.b_status.FlatAppearance.BorderColor = System.Drawing.SystemColors.ControlDark;
            this.b_status.FlatAppearance.BorderSize = 0;
            this.b_status.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.b_status.Font = new System.Drawing.Font("Century", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.b_status.Location = new System.Drawing.Point(862, 0);
            this.b_status.Name = "b_status";
            this.b_status.Size = new System.Drawing.Size(220, 73);
            this.b_status.TabIndex = 11;
            this.b_status.Text = "Был";
            this.b_status.UseVisualStyleBackColor = false;
            this.b_status.Click += new System.EventHandler(this.b_status_Click);
            // 
            // cb_journal
            // 
            this.cb_journal.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cb_journal.Font = new System.Drawing.Font("Century", 12F);
            this.cb_journal.FormattingEnabled = true;
            this.cb_journal.Location = new System.Drawing.Point(0, 36);
            this.cb_journal.Name = "cb_journal";
            this.cb_journal.Size = new System.Drawing.Size(447, 31);
            this.cb_journal.TabIndex = 13;
            this.cb_journal.SelectedIndexChanged += new System.EventHandler(this.cb_journal_SelectedIndexChanged);
            // 
            // l_group
            // 
            this.l_group.AutoSize = true;
            this.l_group.Dock = System.Windows.Forms.DockStyle.Left;
            this.l_group.Font = new System.Drawing.Font("Century", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.l_group.Location = new System.Drawing.Point(0, 0);
            this.l_group.Name = "l_group";
            this.l_group.Size = new System.Drawing.Size(104, 23);
            this.l_group.TabIndex = 12;
            this.l_group.Text = "Журналы";
            // 
            // p_hide
            // 
            this.p_hide.BackColor = System.Drawing.SystemColors.ControlDark;
            this.p_hide.Controls.Add(this.l_inf);
            this.p_hide.Controls.Add(this.b_excel);
            this.p_hide.Controls.Add(this.l_group);
            this.p_hide.Controls.Add(this.b_status);
            this.p_hide.Controls.Add(this.cb_journal);
            this.p_hide.Dock = System.Windows.Forms.DockStyle.Top;
            this.p_hide.Location = new System.Drawing.Point(0, 0);
            this.p_hide.Name = "p_hide";
            this.p_hide.Size = new System.Drawing.Size(1082, 73);
            this.p_hide.TabIndex = 14;
            // 
            // b_excel
            // 
            this.b_excel.BackColor = System.Drawing.SystemColors.ControlDark;
            this.b_excel.Dock = System.Windows.Forms.DockStyle.Right;
            this.b_excel.FlatAppearance.BorderColor = System.Drawing.SystemColors.ControlDark;
            this.b_excel.FlatAppearance.BorderSize = 0;
            this.b_excel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.b_excel.Font = new System.Drawing.Font("Century", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.b_excel.Location = new System.Drawing.Point(642, 0);
            this.b_excel.Name = "b_excel";
            this.b_excel.Size = new System.Drawing.Size(220, 73);
            this.b_excel.TabIndex = 14;
            this.b_excel.Text = "Excel";
            this.b_excel.UseVisualStyleBackColor = false;
            this.b_excel.Click += new System.EventHandler(this.b_excel_Click);
            // 
            // lv_journal
            // 
            this.lv_journal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lv_journal.Font = new System.Drawing.Font("Consolas", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lv_journal.FullRowSelect = true;
            this.lv_journal.HideSelection = false;
            this.lv_journal.Location = new System.Drawing.Point(0, 73);
            this.lv_journal.Margin = new System.Windows.Forms.Padding(10);
            this.lv_journal.Name = "lv_journal";
            this.lv_journal.Size = new System.Drawing.Size(1082, 480);
            this.lv_journal.TabIndex = 15;
            this.lv_journal.UseCompatibleStateImageBehavior = false;
            this.lv_journal.View = System.Windows.Forms.View.List;
            this.lv_journal.SelectedIndexChanged += new System.EventHandler(this.lv_journal_SelectedIndexChanged);
            // 
            // l_inf
            // 
            this.l_inf.AutoSize = true;
            this.l_inf.Dock = System.Windows.Forms.DockStyle.Right;
            this.l_inf.Font = new System.Drawing.Font("Century Gothic", 25.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.l_inf.Location = new System.Drawing.Point(584, 0);
            this.l_inf.Name = "l_inf";
            this.l_inf.Size = new System.Drawing.Size(58, 49);
            this.l_inf.TabIndex = 15;
            this.l_inf.Text = "...";
            this.toolTip1.SetToolTip(this.l_inf, "Количество присутствующих учеников");
            // 
            // toolTip1
            // 
            this.toolTip1.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            // 
            // f_journal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.ClientSize = new System.Drawing.Size(1082, 553);
            this.Controls.Add(this.lv_journal);
            this.Controls.Add(this.p_hide);
            this.Name = "f_journal";
            this.Text = "Посещение";
            this.Load += new System.EventHandler(this.f_journal_Load);
            this.p_hide.ResumeLayout(false);
            this.p_hide.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button b_status;
        private System.Windows.Forms.ComboBox cb_journal;
        private System.Windows.Forms.Label l_group;
        private System.Windows.Forms.Panel p_hide;
        private System.Windows.Forms.ListView lv_journal;
        private System.Windows.Forms.Button b_excel;
        private System.Windows.Forms.Label l_inf;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}
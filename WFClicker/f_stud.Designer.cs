namespace WFClicker
{
    partial class f_stud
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(f_stud));
            this.lv_stud = new System.Windows.Forms.ListView();
            this.b_add = new System.Windows.Forms.Button();
            this.p_hide = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.l_inf = new System.Windows.Forms.Label();
            this.l_fio = new System.Windows.Forms.Label();
            this.cb_group = new System.Windows.Forms.ComboBox();
            this.tb_fio = new System.Windows.Forms.TextBox();
            this.l_group = new System.Windows.Forms.Label();
            this.b_del = new System.Windows.Forms.Button();
            this.b_update = new System.Windows.Forms.Button();
            this.cb_pin = new System.Windows.Forms.CheckBox();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.tsb_find = new System.Windows.Forms.ToolStripButton();
            this.tsTB_find = new System.Windows.Forms.ToolStripTextBox();
            this.cb_filter = new System.Windows.Forms.CheckBox();
            this.p_hide.SuspendLayout();
            this.panel1.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lv_stud
            // 
            this.lv_stud.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lv_stud.Font = new System.Drawing.Font("Consolas", 12F);
            this.lv_stud.FullRowSelect = true;
            this.lv_stud.HideSelection = false;
            this.lv_stud.Location = new System.Drawing.Point(0, 30);
            this.lv_stud.MultiSelect = false;
            this.lv_stud.Name = "lv_stud";
            this.lv_stud.Size = new System.Drawing.Size(862, 523);
            this.lv_stud.TabIndex = 0;
            this.lv_stud.UseCompatibleStateImageBehavior = false;
            this.lv_stud.SelectedIndexChanged += new System.EventHandler(this.lv_stud_SelectedIndexChanged);
            // 
            // b_add
            // 
            this.b_add.BackColor = System.Drawing.SystemColors.ControlDark;
            this.b_add.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.b_add.FlatAppearance.BorderColor = System.Drawing.SystemColors.ControlDark;
            this.b_add.FlatAppearance.BorderSize = 0;
            this.b_add.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.b_add.Font = new System.Drawing.Font("Century", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.b_add.Location = new System.Drawing.Point(0, 501);
            this.b_add.Name = "b_add";
            this.b_add.Size = new System.Drawing.Size(320, 52);
            this.b_add.TabIndex = 9;
            this.b_add.Text = "Добавить";
            this.b_add.UseVisualStyleBackColor = false;
            this.b_add.Click += new System.EventHandler(this.b_add_Click);
            // 
            // p_hide
            // 
            this.p_hide.BackColor = System.Drawing.SystemColors.ControlDark;
            this.p_hide.Controls.Add(this.panel1);
            this.p_hide.Controls.Add(this.b_del);
            this.p_hide.Controls.Add(this.b_update);
            this.p_hide.Controls.Add(this.b_add);
            this.p_hide.Dock = System.Windows.Forms.DockStyle.Right;
            this.p_hide.Location = new System.Drawing.Point(862, 0);
            this.p_hide.Name = "p_hide";
            this.p_hide.Size = new System.Drawing.Size(320, 553);
            this.p_hide.TabIndex = 8;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ControlDark;
            this.panel1.Controls.Add(this.cb_filter);
            this.panel1.Controls.Add(this.cb_pin);
            this.panel1.Controls.Add(this.l_inf);
            this.panel1.Controls.Add(this.l_fio);
            this.panel1.Controls.Add(this.cb_group);
            this.panel1.Controls.Add(this.tb_fio);
            this.panel1.Controls.Add(this.l_group);
            this.panel1.Location = new System.Drawing.Point(16, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(292, 363);
            this.panel1.TabIndex = 9;
            // 
            // l_inf
            // 
            this.l_inf.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.l_inf.AutoSize = true;
            this.l_inf.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.l_inf.Location = new System.Drawing.Point(62, 18);
            this.l_inf.Name = "l_inf";
            this.l_inf.Size = new System.Drawing.Size(173, 46);
            this.l_inf.TabIndex = 2;
            this.l_inf.Text = "Добавление \r\nновых учеников";
            this.l_inf.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // l_fio
            // 
            this.l_fio.AutoSize = true;
            this.l_fio.Font = new System.Drawing.Font("Century", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.l_fio.Location = new System.Drawing.Point(3, 92);
            this.l_fio.Name = "l_fio";
            this.l_fio.Size = new System.Drawing.Size(60, 23);
            this.l_fio.TabIndex = 3;
            this.l_fio.Text = "ФИО";
            // 
            // cb_group
            // 
            this.cb_group.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cb_group.Font = new System.Drawing.Font("Century", 12F);
            this.cb_group.FormattingEnabled = true;
            this.cb_group.Location = new System.Drawing.Point(3, 207);
            this.cb_group.Name = "cb_group";
            this.cb_group.Size = new System.Drawing.Size(286, 31);
            this.cb_group.TabIndex = 6;
            // 
            // tb_fio
            // 
            this.tb_fio.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tb_fio.Font = new System.Drawing.Font("Century", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tb_fio.Location = new System.Drawing.Point(3, 118);
            this.tb_fio.Name = "tb_fio";
            this.tb_fio.Size = new System.Drawing.Size(286, 32);
            this.tb_fio.TabIndex = 4;
            this.tb_fio.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.tb_fio.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tb_fio_KeyPress);
            // 
            // l_group
            // 
            this.l_group.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.l_group.AutoSize = true;
            this.l_group.Font = new System.Drawing.Font("Century", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.l_group.Location = new System.Drawing.Point(3, 181);
            this.l_group.Name = "l_group";
            this.l_group.Size = new System.Drawing.Size(79, 23);
            this.l_group.TabIndex = 5;
            this.l_group.Text = "Группа";
            // 
            // b_del
            // 
            this.b_del.BackColor = System.Drawing.SystemColors.ControlDark;
            this.b_del.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.b_del.FlatAppearance.BorderColor = System.Drawing.SystemColors.ControlDark;
            this.b_del.FlatAppearance.BorderSize = 0;
            this.b_del.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.b_del.Font = new System.Drawing.Font("Century", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.b_del.Location = new System.Drawing.Point(0, 381);
            this.b_del.Name = "b_del";
            this.b_del.Size = new System.Drawing.Size(320, 60);
            this.b_del.TabIndex = 10;
            this.b_del.Text = "Удалить";
            this.b_del.UseVisualStyleBackColor = false;
            this.b_del.Click += new System.EventHandler(this.b_del_Click);
            // 
            // b_update
            // 
            this.b_update.BackColor = System.Drawing.SystemColors.ControlDark;
            this.b_update.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.b_update.FlatAppearance.BorderColor = System.Drawing.SystemColors.ControlDark;
            this.b_update.FlatAppearance.BorderSize = 0;
            this.b_update.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.b_update.Font = new System.Drawing.Font("Century", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.b_update.Location = new System.Drawing.Point(0, 441);
            this.b_update.Name = "b_update";
            this.b_update.Size = new System.Drawing.Size(320, 60);
            this.b_update.TabIndex = 7;
            this.b_update.Text = "Изменить";
            this.b_update.UseVisualStyleBackColor = false;
            this.b_update.Click += new System.EventHandler(this.b_update_Click);
            // 
            // cb_pin
            // 
            this.cb_pin.AutoSize = true;
            this.cb_pin.Font = new System.Drawing.Font("Century", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.cb_pin.Location = new System.Drawing.Point(7, 244);
            this.cb_pin.Name = "cb_pin";
            this.cb_pin.Size = new System.Drawing.Size(116, 25);
            this.cb_pin.TabIndex = 7;
            this.cb_pin.Text = "закрепить";
            this.cb_pin.UseVisualStyleBackColor = true;
            // 
            // toolStrip1
            // 
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsb_find,
            this.tsTB_find});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
            this.toolStrip1.Size = new System.Drawing.Size(862, 35);
            this.toolStrip1.TabIndex = 9;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // tsb_find
            // 
            this.tsb_find.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsb_find.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.tsb_find.Image = ((System.Drawing.Image)(resources.GetObject("tsb_find.Image")));
            this.tsb_find.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsb_find.Name = "tsb_find";
            this.tsb_find.Size = new System.Drawing.Size(72, 32);
            this.tsb_find.Text = "Найти";
            this.tsb_find.Click += new System.EventHandler(this.tsb_find_Click);
            // 
            // tsTB_find
            // 
            this.tsTB_find.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tsTB_find.Name = "tsTB_find";
            this.tsTB_find.Size = new System.Drawing.Size(300, 35);
            // 
            // cb_filter
            // 
            this.cb_filter.AutoSize = true;
            this.cb_filter.Font = new System.Drawing.Font("Century", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.cb_filter.Location = new System.Drawing.Point(196, 244);
            this.cb_filter.Name = "cb_filter";
            this.cb_filter.Size = new System.Drawing.Size(93, 25);
            this.cb_filter.TabIndex = 8;
            this.cb_filter.Text = "фильтр";
            this.cb_filter.UseVisualStyleBackColor = true;
            this.cb_filter.CheckedChanged += new System.EventHandler(this.cb_filter_CheckedChanged);
            // 
            // f_stud
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.ClientSize = new System.Drawing.Size(1182, 553);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.p_hide);
            this.Controls.Add(this.lv_stud);
            this.Name = "f_stud";
            this.Text = "Ученики";
            this.Load += new System.EventHandler(this.f_stud_Load);
            this.p_hide.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListView lv_stud;
        private System.Windows.Forms.Button b_add;
        private System.Windows.Forms.Panel p_hide;
        private System.Windows.Forms.Label l_inf;
        private System.Windows.Forms.Label l_group;
        private System.Windows.Forms.TextBox tb_fio;
        private System.Windows.Forms.Label l_fio;
        private System.Windows.Forms.ComboBox cb_group;
        private System.Windows.Forms.Button b_update;
        private System.Windows.Forms.Button b_del;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.CheckBox cb_pin;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton tsb_find;
        private System.Windows.Forms.ToolStripTextBox tsTB_find;
        private System.Windows.Forms.CheckBox cb_filter;
    }
}
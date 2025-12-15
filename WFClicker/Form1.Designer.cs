namespace WFClicker
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.b_open = new System.Windows.Forms.Button();
            this.l_inf = new System.Windows.Forms.Label();
            this.p_hide = new System.Windows.Forms.Panel();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.tsddb_menu = new System.Windows.Forms.ToolStripDropDownButton();
            this.добавить_tsmAdd = new System.Windows.Forms.ToolStripMenuItem();
            this.изменить_tsmUpd = new System.Windows.Forms.ToolStripMenuItem();
            this.удалить_tsmRem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripButton1 = new System.Windows.Forms.ToolStripButton();
            this.lv_group = new System.Windows.Forms.ListView();
            this.p_hide.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // b_open
            // 
            this.b_open.BackColor = System.Drawing.SystemColors.ControlDark;
            this.b_open.Dock = System.Windows.Forms.DockStyle.Right;
            this.b_open.FlatAppearance.BorderColor = System.Drawing.SystemColors.ControlDark;
            this.b_open.FlatAppearance.BorderSize = 0;
            this.b_open.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.b_open.Font = new System.Drawing.Font("Century", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.b_open.Location = new System.Drawing.Point(681, 0);
            this.b_open.Name = "b_open";
            this.b_open.Size = new System.Drawing.Size(201, 59);
            this.b_open.TabIndex = 6;
            this.b_open.Text = "ОТКРЫТЬ";
            this.b_open.UseVisualStyleBackColor = false;
            this.b_open.Click += new System.EventHandler(this.b_open_Click);
            // 
            // l_inf
            // 
            this.l_inf.AutoSize = true;
            this.l_inf.Font = new System.Drawing.Font("Century Gothic", 25.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.l_inf.Location = new System.Drawing.Point(5, 4);
            this.l_inf.Name = "l_inf";
            this.l_inf.Size = new System.Drawing.Size(58, 49);
            this.l_inf.TabIndex = 2;
            this.l_inf.Text = "...";
            // 
            // p_hide
            // 
            this.p_hide.BackColor = System.Drawing.SystemColors.ControlDark;
            this.p_hide.Controls.Add(this.l_inf);
            this.p_hide.Controls.Add(this.b_open);
            this.p_hide.Dock = System.Windows.Forms.DockStyle.Top;
            this.p_hide.Location = new System.Drawing.Point(0, 35);
            this.p_hide.Name = "p_hide";
            this.p_hide.Size = new System.Drawing.Size(882, 59);
            this.p_hide.TabIndex = 7;
            // 
            // toolStrip1
            // 
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsddb_menu,
            this.toolStripButton1});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
            this.toolStrip1.Size = new System.Drawing.Size(882, 35);
            this.toolStrip1.TabIndex = 8;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // tsddb_menu
            // 
            this.tsddb_menu.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsddb_menu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.добавить_tsmAdd,
            this.изменить_tsmUpd,
            this.удалить_tsmRem});
            this.tsddb_menu.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tsddb_menu.Image = ((System.Drawing.Image)(resources.GetObject("tsddb_menu.Image")));
            this.tsddb_menu.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsddb_menu.Name = "tsddb_menu";
            this.tsddb_menu.Size = new System.Drawing.Size(137, 32);
            this.tsddb_menu.Text = "Управление";
            // 
            // добавить_tsmAdd
            // 
            this.добавить_tsmAdd.Name = "добавить_tsmAdd";
            this.добавить_tsmAdd.Size = new System.Drawing.Size(224, 32);
            this.добавить_tsmAdd.Text = "Добавить";
            this.добавить_tsmAdd.Click += new System.EventHandler(this.добавить_tsmAdd_Click);
            // 
            // изменить_tsmUpd
            // 
            this.изменить_tsmUpd.Name = "изменить_tsmUpd";
            this.изменить_tsmUpd.Size = new System.Drawing.Size(224, 32);
            this.изменить_tsmUpd.Text = "Изменить";
            this.изменить_tsmUpd.Click += new System.EventHandler(this.изменить_tsmUpd_Click);
            // 
            // удалить_tsmRem
            // 
            this.удалить_tsmRem.Name = "удалить_tsmRem";
            this.удалить_tsmRem.Size = new System.Drawing.Size(224, 32);
            this.удалить_tsmRem.Text = "Удалить";
            this.удалить_tsmRem.Click += new System.EventHandler(this.удалить_tsmRem_Click);
            // 
            // toolStripButton1
            // 
            this.toolStripButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButton1.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.toolStripButton1.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton1.Image")));
            this.toolStripButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton1.Name = "toolStripButton1";
            this.toolStripButton1.Size = new System.Drawing.Size(94, 32);
            this.toolStripButton1.Text = "Ученики";
            this.toolStripButton1.Click += new System.EventHandler(this.toolStripButton1_Click);
            // 
            // lv_group
            // 
            this.lv_group.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lv_group.Font = new System.Drawing.Font("Consolas", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lv_group.FullRowSelect = true;
            this.lv_group.HideSelection = false;
            this.lv_group.Location = new System.Drawing.Point(0, 94);
            this.lv_group.Margin = new System.Windows.Forms.Padding(10);
            this.lv_group.Name = "lv_group";
            this.lv_group.Size = new System.Drawing.Size(882, 459);
            this.lv_group.TabIndex = 10;
            this.lv_group.UseCompatibleStateImageBehavior = false;
            this.lv_group.View = System.Windows.Forms.View.List;
            this.lv_group.SelectedIndexChanged += new System.EventHandler(this.lv_group_SelectedIndexChanged);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.ClientSize = new System.Drawing.Size(882, 553);
            this.Controls.Add(this.lv_group);
            this.Controls.Add(this.p_hide);
            this.Controls.Add(this.toolStrip1);
            this.Name = "Form1";
            this.Text = "Группы";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.p_hide.ResumeLayout(false);
            this.p_hide.PerformLayout();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button b_open;
        private System.Windows.Forms.Label l_inf;
        private System.Windows.Forms.Panel p_hide;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripDropDownButton tsddb_menu;
        private System.Windows.Forms.ToolStripMenuItem добавить_tsmAdd;
        private System.Windows.Forms.ToolStripMenuItem изменить_tsmUpd;
        private System.Windows.Forms.ToolStripMenuItem удалить_tsmRem;
        private System.Windows.Forms.ToolStripButton toolStripButton1;
        private System.Windows.Forms.ListView lv_group;
    }
}


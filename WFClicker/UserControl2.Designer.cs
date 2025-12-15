namespace WFClicker
{
    partial class UserControl2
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

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.tb_namegroup = new System.Windows.Forms.TextBox();
            this.b_add = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.p_hide = new System.Windows.Forms.Panel();
            this.p_hide.SuspendLayout();
            this.SuspendLayout();
            // 
            // tb_namegroup
            // 
            this.tb_namegroup.Dock = System.Windows.Forms.DockStyle.Top;
            this.tb_namegroup.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tb_namegroup.Location = new System.Drawing.Point(0, 34);
            this.tb_namegroup.Name = "tb_namegroup";
            this.tb_namegroup.Size = new System.Drawing.Size(500, 45);
            this.tb_namegroup.TabIndex = 1;
            this.tb_namegroup.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.tb_namegroup.TextChanged += new System.EventHandler(this.tb_namegroup_TextChanged);
            this.tb_namegroup.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tb_namegroup_KeyPress);
            // 
            // b_add
            // 
            this.b_add.BackColor = System.Drawing.SystemColors.ControlDark;
            this.b_add.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.b_add.FlatAppearance.BorderColor = System.Drawing.SystemColors.ControlDark;
            this.b_add.FlatAppearance.BorderSize = 0;
            this.b_add.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.b_add.Font = new System.Drawing.Font("Century", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.b_add.Location = new System.Drawing.Point(0, 138);
            this.b_add.Margin = new System.Windows.Forms.Padding(1);
            this.b_add.Name = "b_add";
            this.b_add.Padding = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.b_add.Size = new System.Drawing.Size(500, 53);
            this.b_add.TabIndex = 3;
            this.b_add.Text = "ИЗМЕНИТЬ";
            this.b_add.UseVisualStyleBackColor = false;
            this.b_add.Click += new System.EventHandler(this.b_add_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Dock = System.Windows.Forms.DockStyle.Top;
            this.label1.Font = new System.Drawing.Font("Century Gothic", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.ForeColor = System.Drawing.SystemColors.Window;
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(147, 34);
            this.label1.TabIndex = 2;
            this.label1.Text = "название";
            // 
            // p_hide
            // 
            this.p_hide.BackColor = System.Drawing.SystemColors.ControlDark;
            this.p_hide.Controls.Add(this.tb_namegroup);
            this.p_hide.Controls.Add(this.b_add);
            this.p_hide.Controls.Add(this.label1);
            this.p_hide.Dock = System.Windows.Forms.DockStyle.Fill;
            this.p_hide.Location = new System.Drawing.Point(0, 0);
            this.p_hide.Name = "p_hide";
            this.p_hide.Size = new System.Drawing.Size(500, 191);
            this.p_hide.TabIndex = 5;
            // 
            // UserControl2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.Controls.Add(this.p_hide);
            this.Name = "UserControl2";
            this.Size = new System.Drawing.Size(500, 191);
            this.p_hide.ResumeLayout(false);
            this.p_hide.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TextBox tb_namegroup;
        private System.Windows.Forms.Button b_add;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel p_hide;
    }
}

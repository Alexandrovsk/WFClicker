using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace WFClicker
{
    public partial class UserControl2 : UserControl
    {
        string old_name;
        public UserControl2(string name)
        {
            InitializeComponent();
            old_name = name;
            tb_namegroup.Text = name;
        }

        private void b_add_Click(object sender, EventArgs e)
        {
            string text = tb_namegroup.Text;
            if (text != String.Empty && tb_namegroup.Text != old_name)
            {
                Form1.Comand($"UPDATE groups SET name_group = '{tb_namegroup.Text}' WHERE name_group = '{old_name}';");
                tb_namegroup.Text = String.Empty;

                Form1 mainForm = Application.OpenForms.OfType<Form1>().FirstOrDefault();//ссылка на форму
                mainForm.Update_Table_Group();

                this.FindForm()?.Close(); // закрываем форму
            }
            else
            {
                MessageBox.Show("Заполните поле с названием группы", "Внимание");
            }
        }

        private void tb_namegroup_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (Form1.forbiddenChars.Contains(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true; // Отменяем ввод символа
                MessageBox.Show($"Символ '{e.KeyChar}' запрещен для названия группы!",
                               "Недопустимый символ",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void tb_namegroup_TextChanged(object sender, EventArgs e)
        {
            string originalText = tb_namegroup.Text;
            string cleanedText = CleanText(originalText);

            if (originalText != cleanedText)
            {
                int cursorPosition = tb_namegroup.SelectionStart;
                tb_namegroup.Text = cleanedText;
                tb_namegroup.SelectionStart = Math.Max(0, cursorPosition - 1);

                MessageBox.Show("Удалены запрещенные символы!", "Внимание",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }


        private string CleanText(string text)
        {
            if (string.IsNullOrEmpty(text))
                return text;

            // Удаляем все запрещенные символы
            StringBuilder cleaned = new StringBuilder();
            foreach (char c in text)
            {
                if (!Form1.forbiddenChars.Contains(c))
                {
                    cleaned.Append(c);
                }
            }

            return cleaned.ToString();
        }
    }
}

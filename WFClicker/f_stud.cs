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

namespace WFClicker
{
    public partial class f_stud : Form
    {
        List<string> name_group;

        public f_stud(List<string> group)
        {
            InitializeComponent();
            this.name_group = group;
        }

        private void f_stud_Load(object sender, EventArgs e)
        {
            Form1.Comand("CREATE TABLE IF NOT EXISTS students(idS INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT UNIQUE, fio_stud TEXT NOT NULL, group_stud TEXT NOT NULL)");

            foreach (string name in name_group)
            {
                cb_group.Items.Add(name);
            }

            Update_Table_Group();
        }

        private void b_add_Click(object sender, EventArgs e)
        {
            string fio = tb_fio.Text;
            string group = cb_group.Text;
            if (fio != String.Empty && group != String.Empty)
            {
                Form1.Comand($"INSERT INTO students (fio_stud, group_stud) VALUES ('{fio}', '{group}')");
                tb_fio.Text = String.Empty;
                if (!cb_pin.Checked)
                    cb_group.Text = String.Empty;

                if (cb_filter.Checked)
                    Update_Table_Group(cb_group.Text);
                else
                    Update_Table_Group();

            }
            else
            {
                MessageBox.Show("Заполните все поля", "Внимание");
            }
        }

        /// <summary>
        /// Обновление таблицы студентов
        /// </summary>
        /// <param name="filter"> для настройки фильтра по группам </param>
        public void Update_Table_Group(string filter = "")
        {
            using (var conect_bd = new SQLiteConnection(Form1.conStr))
            {
                conect_bd.Open(); // подключение

                // Проверяем есть ли записи
                string checkQuery = "SELECT COUNT(*) FROM students";
                using (var command = new SQLiteCommand(checkQuery, conect_bd))
                {
                    int rowCount = Convert.ToInt32(command.ExecuteScalar());

                    if (rowCount > 0)
                    {
                        // Если записи есть
                        // Получаем имена существующей записи
                        string getIdQuery;
                        if (filter != "")
                            getIdQuery = $"SELECT idS, fio_stud, group_stud FROM students WHERE group_stud = '{filter}'";
                        else
                            getIdQuery = $"SELECT idS, fio_stud, group_stud FROM students";

                        using (var res = new SQLiteCommand(getIdQuery, conect_bd))
                        {
                            using (var reader = res.ExecuteReader())
                            {
                                if (lv_stud.Items.Count > 0)
                                    lv_stud.Items.Clear();

                                // Добавляем колонки в ListView, если они еще не созданы
                                // Это нужно сделать один раз, например, при инициализации формы
                                // Если колонки уже есть, можно пропустить этот блок
                                if (lv_stud.Columns.Count == 0)
                                {
                                    lv_stud.View = View.Details; // Устанавливаем режим отображения
                                    lv_stud.Columns.Add("Номер", 70); // Первая колонка для номера
                                    lv_stud.Columns.Add("ID", 50); // Вторая колонка для ФИО
                                    lv_stud.Columns.Add("ФИО", 200); // Вторая колонка для ФИО
                                    lv_stud.Columns.Add("Группа", 150); // Третья колонка для группы
                                }
                                
                                while (reader.Read())
                                {
                                    // ПРАВИЛЬНЫЙ СПОСОБ:
                                    // Создаем ListViewItem с текстом для ПЕРВОЙ колонки
                                    var listItem = new ListViewItem((lv_stud.Items.Count + 1).ToString());

                                    // Добавляем остальные колонки как подэлементы
                                    listItem.SubItems.Add(reader.GetInt32(reader.GetOrdinal("idS")).ToString());
                                    listItem.SubItems.Add(reader.GetString(reader.GetOrdinal("fio_stud")));
                                    listItem.SubItems.Add(reader.GetString(reader.GetOrdinal("group_stud")));

                                    lv_stud.Items.Add(listItem);
                                }

                            }
                        }
                    }

                }
            }
        }

        private void lv_stud_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lv_stud.SelectedItems.Count > 0)
            {
                ListViewItem selectedItem = lv_stud.SelectedItems[0]; // первая группа
                tb_fio.Text = selectedItem.SubItems[2].Text; // первая колонка
                cb_group.Text = selectedItem.SubItems[3].Text; // первая колонка
            }
        }

        private void b_update_Click(object sender, EventArgs e)
        {
            if (lv_stud.SelectedItems.Count > 0)
            {
                string fio_new = tb_fio.Text;
                string group_new = cb_group.Text;

                ListViewItem selectedItem = lv_stud.SelectedItems[0]; // получим уникальный id
                int idS = Convert.ToInt32(selectedItem.SubItems[1].Text);


                if (fio_new != String.Empty && group_new != String.Empty)
                {
                    Form1.Comand($"UPDATE students SET fio_stud = '{fio_new}', group_stud = '{group_new}' WHERE idS = {idS}");
                    tb_fio.Text = String.Empty;
                    if (!cb_pin.Checked)
                        cb_group.Text = String.Empty;

                    if (cb_filter.Checked)
                        Update_Table_Group(cb_group.Text);
                    else
                        Update_Table_Group();

                }
                else
                {
                    MessageBox.Show("Заполните все поля", "Внимание");
                }
            }
            else
            {
                MessageBox.Show("Не выбран ученик", "Внимание");
            }
        }

        private void b_del_Click(object sender, EventArgs e)
        {
            if (lv_stud.SelectedItems.Count > 0)
            {
                DialogResult result = MessageBox.Show(
                    "Вы уверены, что хотите удалить ученика?", // текст вопроса
                    "Подтверждение удаления",                 // заголовок окна
                    MessageBoxButtons.YesNo,                  // кнопки Да/Нет
                    MessageBoxIcon.Question,                  // иконка вопроса
                    MessageBoxDefaultButton.Button2);         // кнопка по умолчанию (Нет - безопаснее)

                if (result == DialogResult.Yes)
                {
                    ListViewItem selectedItem = lv_stud.SelectedItems[0]; // первая группа
                    int groupid = Convert.ToInt32(selectedItem.SubItems[1].Text); // первая колонка
                    Form1.Comand($"DELETE FROM groups WHERE _id = {groupid}");
                    Update_Table_Group();
                }
            }
        }

        private void tb_fio_KeyPress(object sender, KeyPressEventArgs e)
        {
            char[] forbiddenChars = {
                '#', '-', '+', '(', ')', '[', ']', '{', '}',
                            '.', ',', ';', ':', '!', '@', '$', '%', '^', '&',
                            '*', '=', '?', '<', '>', '/', '\\', '|', '"', '\'' };
            if (forbiddenChars.Contains(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true; // Отменяем ввод символа
                MessageBox.Show($"Символ '{e.KeyChar}' запрещен для поля ФИО!",
                               "Недопустимый символ",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void cb_filter_CheckedChanged(object sender, EventArgs e)
        {
            if (cb_filter.Checked && cb_group.Text != String.Empty)
            {
                Update_Table_Group(cb_group.Text);
            }
            else
            {
                Update_Table_Group();
            }
        }

        private void tsb_find_Click(object sender, EventArgs e)
        {
            string find = tsTB_find.Text.Trim();

            if (!string.IsNullOrEmpty(find))
            {
                bool found = false;

                // Сначала ищем точное совпадение по ID
                foreach (ListViewItem item in lv_stud.Items)
                {
                    if (item.SubItems[1].Text == find) // ID колонка
                    {
                        item.Selected = true;
                        found = true;
                        break;
                    }
                }

                // Если не нашли по ID, ищем по тексту в других колонках
                if (!found)
                {
                    foreach (ListViewItem item in lv_stud.Items)
                    {
                        for (int i = 0; i < item.SubItems.Count; i++)
                        {
                            // Пропускаем колонку ID, так как её уже проверили
                            if (i == 1) continue;

                            if (item.SubItems[i].Text.IndexOf(find, StringComparison.OrdinalIgnoreCase) >= 0)
                            {
                                item.Selected = true;
                                found = true;
                                break;
                            }
                        }
                    }
                }

                if (!found)
                {
                    MessageBox.Show($"Не найдено: {find}", "Поиск");
                }
            }
            else
            {
                MessageBox.Show("Заполните поле поиска", "Внимание");
            }
        }
    }
}

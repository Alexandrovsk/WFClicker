using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SQLite;
using WFStatus;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WFClicker
{
    public partial class Form1 : Form
    {
        //база данных
        static public string conStr = "Data Source =group.db;";

        // Запрещенные символы для имен таблиц SQLite
        static public char[] forbiddenChars = { ' ', '#', '-', '+', '(', ')', '[', ']', '{', '}',
                            '.', ',', ';', ':', '!', '@', '$', '%', '^', '&',
                            '*', '=', '?', '<', '>', '/', '\\', '|', '"', '\'' };
        public Form1()
        {
            InitializeComponent();
        }

        // Загрузка формы
        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                using (var conect_bd = new SQLiteConnection(conStr))
                {
                    conect_bd.Open(); // подключение
                                      // Создаем таблицу если не существует
                    Comand("CREATE TABLE IF NOT EXISTS groups(_id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT UNIQUE, name_group INTEGER NOT NULL)");
                }
                Update_Table_Group();
                update_label("Успешный запуск");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "2");
            }
        }
        /// <summary>
        /// обновление информационной надписи
        /// </summary>
        /// <param name="text">текст сообщения</param>
        void update_label(string text)
        {
            l_inf.Text = text;
        }

        /// <summary>
        /// обновление видимой таблицы для синхранизации с бд
        /// </summary>
        public void Update_Table_Group()
        {
            using (var conect_bd = new SQLiteConnection(conStr))
            {
                conect_bd.Open(); // подключение

                // Проверяем есть ли записи
                string checkQuery = "SELECT COUNT(*) FROM groups";
                using (var command = new SQLiteCommand(checkQuery, conect_bd))
                {
                    int rowCount = Convert.ToInt32(command.ExecuteScalar());

                    if (rowCount > 0)
                    {
                        // Если записи есть
                        // Получаем имена существующей записи
                        string getIdQuery = "SELECT _id, name_group FROM groups";
                        using (var res = new SQLiteCommand(getIdQuery, conect_bd))
                        {
                            using (var reader = res.ExecuteReader())
                            {
                                if (lv_group.Items.Count > 0)
                                    lv_group.Items.Clear();

                                if (lv_group.Columns.Count == 0)
                                {
                                    lv_group.View = View.Details; // Устанавливаем режим отображения
                                    lv_group.Columns.Add("Номер", 120); // Первая колонка для номера
                                    lv_group.Columns.Add("id", 50); // Вторая колонка для ФИО
                                    lv_group.Columns.Add("Название", 200); // Вторая колонка для ФИО
                                }

                                while (reader.Read())
                                {
                                    // Создаем ListViewItem с текстом для ПЕРВОЙ колонки
                                    var listItem = new ListViewItem((lv_group.Items.Count + 1).ToString());

                                    // Добавляем остальные колонки как подэлементы
                                    listItem.SubItems.Add(reader.GetInt32(reader.GetOrdinal("_id")).ToString());
                                    listItem.SubItems.Add(reader.GetString(reader.GetOrdinal("name_group")));

                                    lv_group.Items.Add(listItem);
                                }

                            }
                        }
                    }

                }
            }
        }

        /// <summary>
        /// Запросы в базу данных
        /// </summary>
        /// <param name="text">текст запроса</param>
        static public void Comand(string text)
        {
            try
            {
                using (var conect_bd = new SQLiteConnection(conStr))
                {
                    conect_bd.Open(); // подключение

                    // запрос 
                    SQLiteCommand com = new SQLiteCommand();
                    com.Connection = conect_bd;
                    com.CommandText = text;
                    com.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "3");
            }
        }

        private void добавить_tsmAdd_Click(object sender, EventArgs e)
        {
            // Создаем новую форму
            Form userForm = new Form();
            userForm.Text = "Укажите название группы";
            userForm.Size = new Size(400, 300);
            userForm.StartPosition = FormStartPosition.CenterScreen;

            // Добавляем UserControl в форму
            UserControl1 userControl = new UserControl1();
            userControl.Dock = DockStyle.Fill;
            userForm.Controls.Add(userControl);

            // Показываем форму
            userForm.ShowDialog(); // для модального окна
        }

        private void b_open_Click(object sender, EventArgs e)
        {
            if (lv_group.SelectedItems.Count > 0)
            {
                ListViewItem selectedItem = lv_group.SelectedItems[0]; // первая группа
                string groupName = selectedItem.SubItems[2].Text; // первая колонка
                
                f_journal f_Journal = new f_journal(groupName);
                f_Journal.ShowDialog();
            }
        }

        private void изменить_tsmUpd_Click(object sender, EventArgs e)
        {
            if (lv_group.SelectedItems.Count > 0)
            {
                // Создаем новую форму
                Form userForm = new Form();
                userForm.Text = "Измените название группы!";
                userForm.Size = new Size(400, 300);
                userForm.StartPosition = FormStartPosition.CenterScreen;

                ListViewItem selectedItem = lv_group.SelectedItems[0]; // первая группа
                string groupName = selectedItem.SubItems[2].Text; // первая колонка

                // Добавляем UserControl в форму
                UserControl2 userControl = new UserControl2(groupName);
                userControl.Dock = DockStyle.Fill;
                userForm.Controls.Add(userControl);

                // Показываем форму
                userForm.ShowDialog(); // для модального окна
            }
            else
            {
                MessageBox.Show("Выберите группу из списка!");
            }
        }

        private void удалить_tsmRem_Click(object sender, EventArgs e)
        {
            if (lv_group.SelectedItems.Count > 0)
            {
                DialogResult result = MessageBox.Show(
                    "Вы уверены, что хотите удалить группу?", // текст вопроса
                    "Подтверждение удаления",                 // заголовок окна
                    MessageBoxButtons.YesNo,                  // кнопки Да/Нет
                    MessageBoxIcon.Question,                  // иконка вопроса
                    MessageBoxDefaultButton.Button2);         // кнопка по умолчанию (Нет - безопаснее)

                if (result == DialogResult.Yes)
                {
                    ListViewItem selectedItem = lv_group.SelectedItems[0]; // первая группа
                    int groupid = Convert.ToInt32(selectedItem.SubItems[1].Text); // первая колонка
                    Comand($"DELETE FROM groups WHERE _id = {groupid}");
                    Update_Table_Group();
                }
            }
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            List<string> list_group = new List<string>();
            foreach (ListViewItem item in lv_group.Items)
            {
                // item.SubItems[2].Text - это третья колонка (Имя)
                string name = item.SubItems[2].Text;
                list_group.Add(name);
            }

            f_stud f_Stud = new f_stud(list_group);
            f_Stud.ShowDialog();
        }

        private void lv_group_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lv_group.SelectedItems.Count > 0)
            {
                ListViewItem selectedItem = lv_group.SelectedItems[0]; // первая группа
                string groupName = selectedItem.SubItems[2].Text; // первая колонка
                l_inf.Text = groupName;
            }
        }
    }
    
}
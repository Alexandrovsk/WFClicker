using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using OfficeOpenXml;

namespace WFClicker
{
    public partial class f_journal : Form
    {
        private string selectedGroup;
        string name_new_table;

        public f_journal(string selectedGroup_)
        {
            InitializeComponent();

            selectedGroup = selectedGroup_;

            DateTime dateTime = DateTime.Now;
            name_new_table = $"journal_{selectedGroup}_{dateTime:dd_MM_yyyy}";

        }

        private void f_journal_Load(object sender, EventArgs e)
        {
            if (TableExists(name_new_table))
            {
                //Если существует
                UpdateStudentsByGroup(name_new_table);
            }
            else
            {
                //Не существует
                Form1.Comand($"CREATE TABLE IF NOT EXISTS {name_new_table}(idJ INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT UNIQUE, " +
                             $"idStud INTEGER NOT NULL," +
                             $"fio_stud TEXT NOT NULL, " +
                             $"status TEXT NOT NULL)");

                TransferStudent(selectedGroup, name_new_table);

            }

            UpdateListJurnal();
            l_inf.Text = CountStud().ToString();
        }


        /// <summary>
        /// Проверяет по имени таблицы существует ли она
        /// </summary>
        /// <param name="tableName"></param>
        /// <returns>true / false</returns>
        public bool TableExists(string tableName)
        {
            using (var connection = new SQLiteConnection(Form1.conStr))
            {
                connection.Open();

                string query = $@"
                        SELECT COUNT(*) 
                        FROM sqlite_master 
                        WHERE type = 'table' AND name = @TableName";

                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@TableName", tableName);
                    int count = Convert.ToInt32(command.ExecuteScalar());
                    return count > 0;
                }
            }
        }

        /// <summary>
        /// Получить студентов по таблице
        /// </summary>
        /// <param name="tableName"></param>
        public void UpdateStudentsByGroup(string tableName)
        {
            using (var connection = new SQLiteConnection(Form1.conStr))
            {
                connection.Open();

                // Проверяем есть ли записи
                string checkQuery = $"SELECT COUNT(*) FROM {tableName}";
                using (var command = new SQLiteCommand(checkQuery, connection))
                {
                    int rowCount = Convert.ToInt32(command.ExecuteScalar());

                    if (rowCount > 0)
                    {
                        // Если записи есть
                        // Получаем имена существующей записи
                        string getIdQuery = $"SELECT idStud, fio_stud, status FROM {tableName}";
                        using (var res = new SQLiteCommand(getIdQuery, connection))
                        {
                            using (var reader = res.ExecuteReader())
                            {
                                if (lv_journal.Items.Count > 0)
                                    lv_journal.Items.Clear();

                                // Добавляем колонки в ListView, если они еще не созданы
                                // Это нужно сделать один раз, например, при инициализации формы
                                // Если колонки уже есть, можно пропустить этот блок
                                if (lv_journal.Columns.Count == 0)
                                {   
                                    lv_journal.View = View.Details; // Устанавливаем режим отображения
                                    lv_journal.Columns.Add("Номер", 80); // Первая колонка для номера
                                    lv_journal.Columns.Add("ID", 50); // Вторая колонка для ФИО
                                    lv_journal.Columns.Add("ФИО", 350); // Вторая колонка для ФИО
                                    lv_journal.Columns.Add("Статус", 150); // Третья колонка для группы
                                }
                                while (reader.Read())
                                {
                                    var listItem = new ListViewItem((lv_journal.Items.Count + 1).ToString());

                                    // Добавляем остальные колонки как подэлементы
                                    listItem.SubItems.Add(reader.GetInt32(reader.GetOrdinal("idStud")).ToString());
                                    listItem.SubItems.Add(reader.GetString(reader.GetOrdinal("fio_stud")));

                                    // Ячейка статуса с жирным шрифтом
                                    listItem.SubItems.Add(reader.GetString(reader.GetOrdinal("status")));
                                    listItem.UseItemStyleForSubItems = false; // Разрешаем индивидуальное форматирование
                                    listItem.SubItems[3].Font = new Font(lv_journal.Font, FontStyle.Bold);

                                    lv_journal.Items.Add(listItem);
                                }

                            }
                        }
                    }

                }
            }
        }
        
        /// <summary>
        /// Выбирает и формирует таблицу с посещениями
        /// </summary>
        /// <param name="groupName"></param>
        /// <param name="todayTableName"></param>
        public void TransferStudent(string groupName, string todayTableName)
        {
            var students = new List<Student>();

            // запрос на учеников определенной группы
            string getStudentsQuery = @"            
                SELECT idS, fio_stud, group_stud 
                FROM students 
                WHERE group_stud = @GroupName";

            // запрос определенного ученика
            string checkQuery = $@"
                    SELECT COUNT(*) 
                    FROM {todayTableName} 
                    WHERE fio_stud = @FioStud";

            using (var connection = new SQLiteConnection(Form1.conStr))
            {
                connection.Open();

                // 1. Получаем всех учеников из указанной группы
                using (var getCommand = new SQLiteCommand(getStudentsQuery, connection))
                {
                    getCommand.Parameters.AddWithValue("@GroupName", groupName);

                    using (var reader = getCommand.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            students.Add(new Student
                            {
                                id = Convert.ToInt32(reader["idS"]),
                                name = reader["fio_stud"].ToString(),
                            });
                        }
                    }
                }

                // 2. Добавляем учеников в таблицу посещаемости (если их еще нет)
                foreach (var student in students)
                {
                    // Проверяем, нет ли уже этого ученика в таблице посещаемости
                    using (var checkCommand = new SQLiteCommand(checkQuery, connection))
                    {
                        checkCommand.Parameters.AddWithValue("@FioStud", student.name);
                        int exists = Convert.ToInt32(checkCommand.ExecuteScalar());

                        if (exists == 0)
                        {
                            // Добавляем ученика
                            string insertQuery = $@"
                            INSERT INTO {todayTableName} (idStud, fio_stud, status) 
                            VALUES (@IDstud, @FioStud, '-')";

                            using (var insertCommand = new SQLiteCommand(insertQuery, connection))
                            {
                                insertCommand.Parameters.AddWithValue("@IDstud", student.id);
                                insertCommand.Parameters.AddWithValue("@FioStud", student.name);
                                insertCommand.ExecuteNonQuery();
                            }
                        }
                    }                    
                }

                // обновляем таблицу на форме
                UpdateStudentsByGroup(todayTableName);
            }
        }

        /// <summary>
        /// Сборка журналов с именем текущей группы
        /// </summary>
        public void UpdateListJurnal()
        {
            using (var connection = new SQLiteConnection(Form1.conStr))
            {
                connection.Open();

                // Получаем все таблицы журналов для текущей группы
                string query = @"
                      SELECT name 
                      FROM sqlite_master 
                      WHERE type = 'table' 
                      AND name LIKE @Pattern 
                      ORDER BY name DESC";

                using (var command = new SQLiteCommand(query, connection))
                {
                    // Паттерн для поиска: journal_НАЗВАНИЕГРУППЫ_ДАТА
                    string pattern = $"journal_{selectedGroup.Replace(" ", "_")}_%";
                    command.Parameters.AddWithValue("@Pattern", pattern);

                    using (var reader = command.ExecuteReader())
                    {
                        // Очищаем комбобокс
                        cb_journal.Items.Clear();

                        // Заполняем комбобокс найденными журналами
                        while (reader.Read())
                        {
                            string tableName = reader["name"].ToString();

                            // Извлекаем дату из названия таблицы
                            string datePart = tableName.Split('_').Last();
                            DateTime journalDate;

                            // Парсим дату из формата dd_MM_yyyy
                            if (DateTime.TryParseExact(datePart, "dd_MM_yyyy", null,
                                System.Globalization.DateTimeStyles.None, out journalDate))
                            {
                                // Добавляем в комбобокс в формате "дата (название таблицы)"
                                string displayText = $"{journalDate:dd.MM.yyyy} ({tableName})";
                                cb_journal.Items.Add(displayText);
                            }
                            else
                            {
                                // Если не удалось распарсить дату, добавляем просто название таблицы
                                cb_journal.Items.Add(tableName);
                            }
                        }
                    }
                }
            }

            // Если есть элементы, выбираем первый
            if (cb_journal.Items.Count > 0)
            {
                cb_journal.SelectedIndex = 0;
            }
        }

        private void b_status_Click(object sender, EventArgs e)
        {
            if (lv_journal.SelectedItems.Count == 0)
            {
                MessageBox.Show("Выберите студента из списка!");
                return;
            }

            ListViewItem selectedStudent = lv_journal.SelectedItems[0];
            int studentId = int.Parse(selectedStudent.SubItems[1].Text);
            string currentJournalTable = name_new_table;
            string newStatus;

            if (selectedStudent.SubItems[3].Text == "-")
            {
                newStatus = "+";
                b_status.Text = "Был";
            }
            else
            {
                newStatus = "-";
                b_status.Text = "Не был";
            }

            using (var connection = new SQLiteConnection(Form1.conStr))
            {
                connection.Open();

                string updateQuery = $@"
                    UPDATE [{currentJournalTable}] 
                    SET status = @NewStatus 
                    WHERE idStud = @StudentId";

                using (var command = new SQLiteCommand(updateQuery, connection))
                {
                    command.Parameters.AddWithValue("@NewStatus", newStatus);
                    command.Parameters.AddWithValue("@StudentId", studentId);
                    int rowsAffected = command.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        selectedStudent.SubItems[3].Text = newStatus;
                    }
                }
            }
            l_inf.Text = CountStud().ToString();
        }

        private void cb_journal_SelectedIndexChanged(object sender, EventArgs e)
        {
            name_new_table = cb_journal.Text;
            UpdateStudentsByGroup(cb_journal.Text);
            l_inf.Text = CountStud().ToString();
        }

        private void b_excel_Click(object sender, EventArgs e)
        {
            using (var connection = new SQLiteConnection(Form1.conStr))
            {
                connection.Open();

                // Получаем список всех журналов группы
                var journalTables = GetJournalTables(selectedGroup);

                if (journalTables.Count == 0)
                {
                    MessageBox.Show("Нет журналов для экспорта!");
                    return;
                }

                // Создаем DataTable для результата
                DataTable resultTable = new DataTable();
                resultTable.TableName = "Посещаемость";

                // Добавляем колонки: ФИО и даты
                resultTable.Columns.Add("ФИО", typeof(string));

                // Добавляем колонки для каждой даты
                foreach (var journal in journalTables)
                {
                    string date = ExtractDateFromTableName(journal);
                    resultTable.Columns.Add(date, typeof(string));
                }

                // Получаем всех уникальных студентов группы
                var allStudents = GetAllStudentsFromJournals(journalTables);

                // Заполняем данные
                foreach (var student in allStudents)
                {
                    DataRow row = resultTable.NewRow();
                    row["ФИО"] = student;

                    // Для каждого журнала получаем статус студента
                    for (int i = 0; i < journalTables.Count; i++)
                    {
                        string status = GetStudentStatus(journalTables[i], student);
                        string dateColumn = resultTable.Columns[i + 1].ColumnName; // +1 потому что первая колонка - ФИО
                        row[dateColumn] = status;
                    }

                    resultTable.Rows.Add(row);
                }

                // Экспортируем в Excel
                ExportToExcel(resultTable, $"Посещаемость_{selectedGroup}_{DateTime.Now:ddMMyyyy}");
            }
        }



        // Получает список всех таблиц журналов для группы
        private List<string> GetJournalTables(string groupName)
        {
            var tables = new List<string>();
    
            using (var connection = new SQLiteConnection(Form1.conStr))
            {
                connection.Open();
        
                string query = @"
                    SELECT name 
                    FROM sqlite_master 
                    WHERE type = 'table' 
                    AND name LIKE @Pattern 
                    ORDER BY name ASC"; // ASC чтобы даты шли в хронологическом порядке

                using (var command = new SQLiteCommand(query, connection))
                {
                    string pattern = $"journal_{groupName.Replace(" ", "_")}_%";
                    command.Parameters.AddWithValue("@Pattern", pattern);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            tables.Add(reader["name"].ToString());
                        }
                    }
                }
            }
    
            return tables;
        }

        // Извлекает только дату из названия таблицы
        private string ExtractDateFromTableName(string tableName)
        {
            // Убираем префикс "journal_НАЗВАНИЕГРУППЫ_" и оставляем только дату
            string prefix = $"journal_{selectedGroup.Replace(" ", "_")}_";
            string datePart = tableName.Replace(prefix, "");

            // Парсим дату из формата dd_MM_yyyy
            if (DateTime.TryParseExact(datePart, "dd_MM_yyyy", null,
                System.Globalization.DateTimeStyles.None, out DateTime date))
            {
                return date.ToString("dd.MM.yyyy");
            }

            return datePart; // возвращаем как есть, если не удалось распарсить
        }

        // Получает всех уникальных студентов из всех журналов
        private List<string> GetAllStudentsFromJournals(List<string> journalTables)
        {
            var students = new HashSet<string>();
    
            using (var connection = new SQLiteConnection(Form1.conStr))
            {
                connection.Open();
        
                foreach (string table in journalTables)
                {
                    string query = $"SELECT DISTINCT fio_stud FROM [{table}] ORDER BY fio_stud";
            
                    using (var command = new SQLiteCommand(query, connection))
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            students.Add(reader["fio_stud"].ToString());
                        }
                    }
                }
            }
    
            return students.ToList();
        }

        // Получает статус студента в конкретном журнале
        private string GetStudentStatus(string tableName, string studentName)
        {
            using (var connection = new SQLiteConnection(Form1.conStr))
            {
                connection.Open();
        
                string query = $"SELECT status FROM [{tableName}] WHERE fio_stud = @StudentName";
        
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@StudentName", studentName);
                    var result = command.ExecuteScalar();
            
                    return result?.ToString() ?? "-"; // Если студента нет в этом журнале, ставим "-"
                }
            }
        }


        // Экспорт в Excel
        private void ExportToExcel(DataTable dataTable, string fileName)
        {
            try
            {
                using (SaveFileDialog saveDialog = new SaveFileDialog())
                {
                    saveDialog.Filter = "Excel Files|*.xlsx";
                    saveDialog.FileName = fileName;
            
                    if (saveDialog.ShowDialog() == DialogResult.OK)
                    {
                        ExportWithEPPlus(dataTable, saveDialog.FileName);
                
                        MessageBox.Show($"Данные успешно экспортированы в файл: {saveDialog.FileName}");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при экспорте в Excel: {ex.Message}");
            }
        }

        private void ExportWithEPPlus(DataTable dataTable, string filePath)
        {
            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Посещаемость");

                // Заголовки
                for (int i = 0; i < dataTable.Columns.Count; i++)
                {
                    worksheet.Cells[1, i + 1].Value = dataTable.Columns[i].ColumnName;
                    worksheet.Cells[1, i + 1].Style.Font.Bold = true;
                }

                // Данные
                for (int row = 0; row < dataTable.Rows.Count; row++)
                {
                    for (int col = 0; col < dataTable.Columns.Count; col++)
                    {
                        worksheet.Cells[row + 2, col + 1].Value = dataTable.Rows[row][col];
                    }
                }

                worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
                package.SaveAs(new FileInfo(filePath));
            }
        }

        /// <summary>
        /// считает количество отмеченных учеников
        /// </summary>
        /// <returns></returns>
        private int CountStud()
        {
            int count_stud = 0;
            if (lv_journal.Items.Count > 0)
            {
                foreach (ListViewItem item in lv_journal.Items)
                {
                    // item.SubItems[3].Text - это четвертая колонка (статус посещения)
                    string status = item.SubItems[3].Text;
                    count_stud += status == "+" ? 1:0;
                }

            }
            return count_stud;
        }

        private void lv_journal_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Проверяем, есть ли выбранные элементы
            if (lv_journal.SelectedItems.Count == 0)
            {
                b_status.Text = "Выберите студента";
                return;
            }

            ListViewItem selectedStudent = lv_journal.SelectedItems[0];

            if (selectedStudent.SubItems[3].Text == "-")
            {
                b_status.Text = "Не был";
            }
            else
            {
                b_status.Text = "Был";
            }
        }
    }

    public class Student
    {
        public int id { set; get; }
        public string name { set; get; }
    }
}

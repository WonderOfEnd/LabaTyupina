using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace WindowsFormsApp
{
    public partial class Form1 : Form
    {
        private MySqlConnection connection;

        public Form1()
        {
            InitializeComponent();
            InitializeDatabaseConnection();
        }

        // Метод инициализации подключения к базе данных
        private void InitializeDatabaseConnection()
        {
            string connectionString = GetConnectionString();
            connection = new MySqlConnection(connectionString);

            try
            {
                connection.Open();
                MessageBox.Show("Соединение с базой данных успешно открыто.");
            }
            catch (Exception ex)
            {
                ShowError("Ошибка при подключении к базе данных.", ex);
            }
        }

        // Метод возвращает строку подключения
        private string GetConnectionString()
        {
            string server = "localhost";
            string database = "specialistselection";
            string username = "root";
            string password = "qqq";
            int port = 3306;

            return $"Server={server};Database={database};User ID={username};Password={password};Port={port};";
        }

        // Универсальный метод для выполнения запросов
        private DataTable ExecuteQuery(string query, params MySqlParameter[] parameters)
        {
            MySqlCommand cmd = new MySqlCommand(query, connection);
            if (parameters.Length > 0)
                cmd.Parameters.AddRange(parameters);

            DataTable table = new DataTable();
            try
            {
                using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                {
                    adapter.Fill(table);
                }
            }
            catch (Exception ex)
            {
                ShowError("Ошибка при выполнении запроса.", ex);
            }
            return table;
        }

        // Загрузка списка таблиц
        private void LoadTables()
        {
            string query = "SHOW TABLES";
            DataTable table = ExecuteQuery(query);

            comboBoxTables.Items.Clear();
            foreach (DataRow row in table.Rows)
            {
                comboBoxTables.Items.Add(row[0].ToString());
            }
        }

        // Загрузка специалистов
        private void LoadSpecialists()
        {
            string query = "SELECT specialist_id FROM skills";
            DataTable table = ExecuteQuery(query);

            comboBoxSpecialists.Items.Clear();
            foreach (DataRow row in table.Rows)
            {
                comboBoxSpecialists.Items.Add(row["specialist_id"].ToString());
            }
        }

        // Загрузка данных таблицы
        private void LoadData(string tableName)
        {
            string query = $"SELECT * FROM {tableName}";
            DataTable table = ExecuteQuery(query);
            dataGridView1.DataSource = table;
        }

        // Добавление специалиста в список кандидатов
        private void AddSpecialistToSelection(int specialistId)
        {
            string query = @"INSERT INTO candidateselection (SELECT * FROM specialists WHERE specialist_id = @specialistId)";
            ExecuteQuery(query, new MySqlParameter("@specialistId", specialistId));

            MessageBox.Show("Специалист успешно добавлен в список кандидатов.");
        }

        // Удаление специалиста
        private void RemoveSpecialistFromSelection(int specialistId)
        {
            string query = "DELETE FROM candidateselection WHERE specialist_id = @specialistId";
            ExecuteQuery(query, new MySqlParameter("@specialistId", specialistId));

            MessageBox.Show("Специалист успешно удалён из списка кандидатов.");
            LoadData("candidateselection");
        }

        // Очищение списка кандидатов
        private void ClearSelection()
        {
            string query = "DELETE FROM candidateselection";
            ExecuteQuery(query);

            MessageBox.Show("Список кандидатов полностью очищен.");
            LoadData("candidateselection");
        }

        // Событие для загрузки таблиц
        private void btnLoadTables_Click(object sender, EventArgs e)
        {
            LoadTables();
        }

        // Событие при выборе таблицы
        private void comboBoxTables_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedTable = comboBoxTables.SelectedItem.ToString();
            LoadData(selectedTable);
            if (selectedTable == "skills")
            {
                LoadSpecialists();
            }
        }

        // Добавление специалиста по кнопке
        private void btnAddToSelection_Click(object sender, EventArgs e)
        {
            if (comboBoxSpecialists.SelectedItem != null && int.TryParse(comboBoxSpecialists.SelectedItem.ToString(), out int specialistId))
            {
                AddSpecialistToSelection(specialistId);
            }
            else
            {
                MessageBox.Show("Ошибка при преобразовании выбранного идентификатора специалиста.");
            }
        }

        // Удаление специалиста по кнопке
        private void btnRemoveFromSelection_Click(object sender, EventArgs e)
        {
            if (comboBoxSpecialists.SelectedItem != null && int.TryParse(comboBoxSpecialists.SelectedItem.ToString(), out int specialistId))
            {
                RemoveSpecialistFromSelection(specialistId);
            }
            else
            {
                MessageBox.Show("Выберите специалиста для удаления.");
            }
        }

        // Очищение списка по кнопке
        private void btnClearSelection_Click(object sender, EventArgs e)
        {
            ClearSelection();
        }

        // Показать сообщение об ошибке
        private void ShowError(string errorMessage, Exception ex)
        {
            DialogResult result = MessageBox.Show(errorMessage + "\n\nПодробнее об ошибке?", "Ошибка", MessageBoxButtons.YesNo, MessageBoxIcon.Error);

            if (result == DialogResult.Yes)
            {
                MessageBox.Show(ex.Message, "Подробности ошибки", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        // Метод для поиска кандидата по имени и фамилии
        private void SearchCandidate(string fullName)
        {
            // Запрос на поиск кандидата по имени и фамилии
            string query = "SELECT * FROM specialists WHERE CONCAT(first_name, ' ', last_name) LIKE @fullName";
            DataTable result = ExecuteQuery(query, new MySqlParameter("@fullName", $"%{fullName}%"));

            if (result.Rows.Count > 0)
            {
                // Показать результат в таблице
                dataGridView1.DataSource = result;
                MessageBox.Show($"Найдено {result.Rows.Count} кандидатов(а).");
            }
            else
            {
                MessageBox.Show("Кандидат не найден.");
            }
        }

        // Событие по нажатию кнопки поиска
        private void btnSearchCandidate_Click(object sender, EventArgs e)
        {
            string fullName = textBoxSearch.Text.Trim();
            if (!string.IsNullOrEmpty(fullName))
            {
                SearchCandidate(fullName);
            }
            else
            {
                MessageBox.Show("Введите имя и фамилию кандидата для поиска.");
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
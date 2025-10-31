using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WindowsFormsApp2
{
    public partial class Form1 : Form
    {
        private SqlConnection connection;
        private string connectionString;
        public Form1()
        {
            connectionString = ConfigurationManager.ConnectionStrings["WindowsFormsApp2.Properties.Settings.connectBD"].ConnectionString;

            InitializeComponent();
            
        }
        //подключение к бд
        private void conect_Button(object sender, EventArgs e)
        {
            try
            {
                connection = new SqlConnection(connectionString);
                connection.Open();
                MessageBox.Show("Подключено успешно.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        //отключение от бд
        private void Disconect_Button(object sender, EventArgs e)
        {
            if (connection != null && connection.State == System.Data.ConnectionState.Open)
            {
                connection.Close();
                MessageBox.Show("Подключение закрыто.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Нет активного соединения.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        //Общий метод для выполнения запроса и отображения результатов
        private void ShowQueryResults(string query)
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand(query, connection))
                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }
        private void button3_Click(object sender, EventArgs e)
        {
            string query = "SELECT * FROM Coffee"; 
            ShowQueryResults(query);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string query = "SELECT DISTINCT Type FROM Coffee"; 
            ShowQueryResults(query);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            string query = "SELECT * FROM Coffee WHERE Type = 'Arabica'";
            ShowQueryResults(query);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            string query = "SELECT * FROM Coffee WHERE Type = 'Robusta'";
            ShowQueryResults(query);
        }

        private void button7_Click(object sender, EventArgs e)
        {
            string query = "SELECT * FROM Coffee WHERE Type = 'Blend'";
            ShowQueryResults(query);
        }

        private void button8_Click(object sender, EventArgs e)
        {
            string query = "SELECT Name, Weighgramm FROM Coffee WHERE Weighgramm <= 200";
            ShowQueryResults(query);
        }

        private void button9_Click(object sender, EventArgs e)
        {
            string query = @"SELECT * FROM Coffee
                     WHERE CostPrice = (SELECT MIN(CostPrice) FROM Coffee)";
            ShowQueryResults(query);
        }

        private void button10_Click(object sender, EventArgs e)
        {
            string query = @"SELECT * FROM Coffee
                     WHERE CostPrice = (SELECT MAX(CostPrice) FROM Coffee)";
            ShowQueryResults(query);
        }

        private void button11_Click(object sender, EventArgs e)
        {
            string query = "SELECT AVG(CostPrice) AS AverageCost FROM Coffee"; 
            try
            {
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    object result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        MessageBox.Show($"Средняя себестоимость кофе: {result}", "Результат");
                    }
                    else
                    {
                        MessageBox.Show("Нет данных или таблица пуста.", "Информация");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при выполнении запроса: {ex.Message}");
            }
        }

        private void button14_Click(object sender, EventArgs e)
        {
            string query = @"SELECT COUNT(DISTINCT Type) AS SortCount
                     FROM Coffee
                     WHERE CostPrice = (SELECT MIN(CostPrice) FROM Coffee)";
            try
            {
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    object result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        MessageBox.Show($"Количество сортов кофе с минимальной себестоимостью: {result}", "Результат");
                    }
                    else
                    {
                        MessageBox.Show("Нет данных или таблица пуста.", "Информация");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка выполнения запроса: {ex.Message}");
            }
        }

        private void button13_Click(object sender, EventArgs e)
        {
            string query = @"SELECT COUNT(DISTINCT Type) AS SortCount
                     FROM Coffee
                     WHERE CostPrice = (SELECT MAX(CostPrice) FROM Coffee)";
            try
            {
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    object result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        MessageBox.Show($"Количество сортов кофе с максимальной  себестоимостью: {result}", "Результат");
                    }
                    else
                    {
                        MessageBox.Show("Нет данных или таблица пуста.", "Информация");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка выполнения запроса: {ex.Message}");
            }
        }

        private void button12_Click(object sender, EventArgs e)
        {
            string query = @"SELECT 
                        SUM(CASE WHEN Type = 'Arabica' THEN 1 ELSE 0 END) AS ArabicaCount,
                        SUM(CASE WHEN Type = 'Robusta' THEN 1 ELSE 0 END) AS RobustaCount,
                        SUM(CASE WHEN Type IN ('Cupash', 'Blend') THEN 1 ELSE 0 END) AS BlendsCount
                     FROM Coffee";

            try
            {
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int arabicaCount = reader["ArabicaCount"] != DBNull.Value ? Convert.ToInt32(reader["ArabicaCount"]) : 0;
                            int robustaCount = reader["RobustaCount"] != DBNull.Value ? Convert.ToInt32(reader["RobustaCount"]) : 0;
                            int blendsCount = reader["BlendsCount"] != DBNull.Value ? Convert.ToInt32(reader["BlendsCount"]) : 0;

                            MessageBox.Show($"Арабика: {arabicaCount}\nРобуста: {robustaCount}\nКупажи/бленды: {blendsCount}", "Количество сортов");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при выполнении запроса: {ex.Message}");
            }
        }
        //добовление в таблицу данных(Id вводить не надо он прописывается автоматически )
        private void add_Button_Click(object sender, EventArgs e)
        {
            string input = Text_Vod.Text.Trim();

            string[] parts = input.Split(',');

            if (parts.Length != 6)
            {
                MessageBox.Show("Пожалуйста, введите данные в правильном формате: Name,CountryOriginal,Type,Discription,Weighgramm,CostPrice");
                return;
            }

            string name = parts[0].Trim();
            string countryOriginal = parts[1].Trim();
            string type = parts[2].Trim();
            string description = parts[3].Trim();
            string weighgramm = parts[4].Trim();
            string costPrice = parts[5].Trim();

            if ( string.IsNullOrEmpty(name))
            {
                MessageBox.Show(" Name не может быть пустыми.");
                return;
            }

            string query = @"INSERT INTO Coffee ( Name, CountryOriginal, Type, Discription, Weighgramm, CostPrice)
                     VALUES (@Name, @CountryOriginal, @Type, @Discription, @Weighgramm, @CostPrice)";

            try
            {
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    
                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.Parameters.AddWithValue("@CountryOriginal", countryOriginal);
                    cmd.Parameters.AddWithValue("@Type", type);
                    cmd.Parameters.AddWithValue("@Discription", description);
                    cmd.Parameters.AddWithValue("@Weighgramm", weighgramm);
                    cmd.Parameters.AddWithValue("@CostPrice", costPrice);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Данные добавлены успешно.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления: {ex.Message}");
            }

        }

        private void DeleteByName_Button_Click(object sender, EventArgs e)
        {
            string nameToDelete = TextBoxName.Text.Trim();

            if (string.IsNullOrEmpty(nameToDelete))
            {
                MessageBox.Show("Пожалуйста, введите имя для удаления");
                return;
            }

            string deleteQuery = "DELETE FROM Coffee WHERE Name = @Name";

            try
            {
                using (SqlCommand cmd = new SqlCommand(deleteQuery, connection))
                {
                    cmd.Parameters.AddWithValue("@Name", nameToDelete);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show($"Удалено записей: {rowsAffected}");
                    }
                    else
                    {
                        MessageBox.Show("Записи с таким именем не найдены");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении: {ex.Message}");
            }
        }

        /*private void Update_Button_Click(object sender, EventArgs e)
        {
            int selectedId;
            if (!int.TryParse(TextBoxId.Text, out selectedId))
            {
                MessageBox.Show("Пожалуйста, введите валидный Id для обновления");
                return;
            }

            string input = Text_Vod.Text.Trim();

            string[] parts = input.Split(',');

            if (parts.Length != 6)
            {
                MessageBox.Show("Пожалуйста, введите данные в правильном формате: Name,CountryOriginal,Type,Discription,Weighgramm,CostPrice");
                return;
            }

            string name = parts[0].Trim();
            string countryOriginal = parts[1].Trim();
            string type = parts[2].Trim();
            string description = parts[3].Trim();
            string weighgramm = parts[4].Trim();
            string costPrice = parts[5].Trim();

            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Name не может быть пустым.");
                return;
            }

            string query = @"UPDATE Coffee SET
                        Name = @Name,
                        CountryOriginal = @CountryOriginal,
                        Type = @Type,
                        Discription = @Discription,
                        Weighgramm = @Weighgramm,
                        CostPrice = @CostPrice
                     WHERE Id = @Id";

            try
            {
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@Id", selectedId);
                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.Parameters.AddWithValue("@CountryOriginal", countryOriginal);
                    cmd.Parameters.AddWithValue("@Type", type);
                    cmd.Parameters.AddWithValue("@Discription", description);
                    cmd.Parameters.AddWithValue("@Weighgramm", weighgramm);
                    cmd.Parameters.AddWithValue("@CostPrice", costPrice);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                        MessageBox.Show("Запись успешно обновлена.");
                    else
                        MessageBox.Show("Запись не найдена или не обновлена.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления: {ex.Message}");
            }
        }*/
        //
        

        private void ShowCoffeeWithCherry(object sender, EventArgs e)
        {
            string query = "SELECT * FROM Coffee WHERE Discription LIKE '%вишни%'";
            try
            {
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    SqlDataReader reader = cmd.ExecuteReader();
                   
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void button18_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(min_text.Text, out int minWeight))
            {
                MessageBox.Show("Пожалуйста, введите корректное число для минимального веса.");
                return;
            }

            if (!int.TryParse(max_text.Text, out int maxWeight))
            {
                MessageBox.Show("Пожалуйста, введите корректное число для максимального веса.");
                return;
            }

            ShowCoffeeByWeight(minWeight, maxWeight);
        }
        private void ShowCoffeeByWeight(int minWeight, int maxWeight)
        {
            string query = "SELECT * FROM Coffee WHERE Weighgramm BETWEEN @MinWeight AND @MaxWeight";
            try
            {
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@MinWeight", minWeight);
                    cmd.Parameters.AddWithValue("@MaxWeight", maxWeight);
                    SqlDataReader reader = cmd.ExecuteReader();
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void country_Click(object sender, EventArgs e)
        {
            string countriesInput = country_text.Text.Trim();

            string[] countries = countriesInput.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                                               .Select(c => c.Trim())
                                               .ToArray();

            ShowCoffeeByCountries(countries);
        }
        private void ShowCoffeeByCountries(string[] countries)
        {
            string inClause = string.Join(",", countries.Select(c => $"'{c}'"));
            string query = $"SELECT * FROM Coffee WHERE CountryOriginal IN ({inClause})";

            try
            {
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    SqlDataReader reader = cmd.ExecuteReader();
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void button16_Click(object sender, EventArgs e)
        {
            string country = textvox_otvet.Text.Trim();

            if (string.IsNullOrEmpty(country))
            {
                MessageBox.Show("Пожалуйста, введите название страны.");
                return;
            }

            ShowCoffeeCountByCountry(country);
        }
        private void ShowCoffeeCountByCountry(string country)
        {
            string query = "SELECT CountryOriginal, COUNT(*) AS CoffeeCount FROM Coffee WHERE CountryOriginal = @Country GROUP BY CountryOriginal";

            try
            {
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@Country", country);
                    SqlDataReader reader = cmd.ExecuteReader();
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    dataGridView1.DataSource = dt; 
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void ShowAverageWeightPerCountry_Click(object sender, EventArgs e)
        {
            string query = "SELECT CountryOriginal, AVG(Weighgramm) AS AverageWeight FROM Coffee GROUP BY CountryOriginal";

            try
            {
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    SqlDataReader reader = cmd.ExecuteReader();
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    dataGridView1.DataSource = dt; 
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void ShowThreeCheapestCoffeeByCountry_Click(object sender, EventArgs e)
        {
            string query = "SELECT TOP 3 * FROM Coffee WHERE CountryOriginal = @Country ORDER BY Cost ASC";

            try
            {
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@Country", country);
                    SqlDataReader reader = cmd.ExecuteReader();
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    dataGridView1.DataSource = dt; 
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        
        private void ShowThreeMostExpensive_Click(object sender, EventArgs e)
        {
            string query = "SELECT TOP 3 * FROM Coffee WHERE CountryOriginal = @Country ORDER BY Cost DESC";

            try
            {
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@Country", country);
                    SqlDataReader reader = cmd.ExecuteReader();
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    dataGridView1.DataSource = dt; 
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }


        private void ShowThreeCheapest_Click(object sender, EventArgs e)
        {
            ShowThreeCheapestCoffeeOverall();
        }
        private void ShowThreeCheapestCoffeeOverall()
        {
            string query = "SELECT TOP 3 * FROM Coffee ORDER BY Cost ASC";

            try
            {
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    SqlDataReader reader = cmd.ExecuteReader();
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    dataGridView1.DataSource = dt; 
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void button17_Click(object sender, EventArgs e)
        {
            ShowThreeCheapestCoffeeOvera();
        }
        private void ShowThreeCheapestCoffeeOvera()
        {
            string query = "SELECT TOP 3 * FROM Coffee ORDER BY Type ASC";

            try
            {
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    SqlDataReader reader = cmd.ExecuteReader();
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    dataGridView1.DataSource = dt; 
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void buttonShowTopCountries_Click(object sender, EventArgs e)
        {
            ShowTop3CountriesByCoffeeVarieties();
        }
        private void ShowTop3CountriesByCoffeeVarieties()
        {
            string query = "SELECT TOP 3 CountryOriginal, COUNT(*) AS SortCount FROM Coffee GROUP BY CountryOriginal ORDER BY SortCount DESC";

            try
            {
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    SqlDataReader reader = cmd.ExecuteReader();
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    dataGridView1.DataSource = dt; 
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при выполнении запроса: " + ex.Message);
            }
        }

        private void But_Click(object sender, EventArgs e)
        {
            ShowTop3CountriesByWeight();
        }
        private void ShowTop3CountriesByWeight()
        {
            string query = @"
        SELECT TOP 3 CountryOriginal, SUM(Weighgramm) AS TotalWeight
        FROM Coffee
        GROUP BY CountryOriginal
        ORDER BY TotalWeight DESC";

            try
            {
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    SqlDataReader reader = cmd.ExecuteReader();
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    dataGridView1.DataSource = dt; 
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при выполнении запроса: " + ex.Message);
            }
        }

        private void button19_Click(object sender, EventArgs e)
        {
            ShowTop3ArabicaVarieties();
        }
        private void ShowTop3ArabicaVarieties()
        {
            string query = @"
        SELECT TOP 3 Name, SUM(Weighgramm) AS TotalWeight
        FROM Coffee
        WHERE Name LIKE '%Arabica%'
        GROUP BY Name
        ORDER BY TotalWeight DESC";

            try
            {
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    SqlDataReader reader = cmd.ExecuteReader();
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    dataGridView1.DataSource = dt; 
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void button20_Click(object sender, EventArgs e)
        {
            ShowTop3RobustaVarieties();
        }
        private void ShowTop3RobustaVarieties()
        {
            string query = @"
        SELECT TOP 3 Name, SUM(Weighgramm) AS TotalWeight
        FROM Coffee
        WHERE Name LIKE '%робуста%'
        GROUP BY Name
        ORDER BY TotalWeight DESC";

            try
            {
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    SqlDataReader reader = cmd.ExecuteReader();
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    dataGridView1.DataSource = dt; 
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void BlendBlend_Click(object sender, EventArgs e)
        {
            ShowTop3BlendedVarieties();
        }
        private void ShowTop3BlendedVarieties()
        {
            string query = @"
        SELECT TOP 3 Name, SUM(Weighgramm) AS TotalWeight
        FROM Coffee
        WHERE Name LIKE '%Cupash%' OR Name LIKE '%Blend%'
        GROUP BY Name
        ORDER BY TotalWeight DESC";

            try
            {
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    SqlDataReader reader = cmd.ExecuteReader();
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    dataGridView1.DataSource = dt; 
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void button21_Click(object sender, EventArgs e)
        {
            ShowTop3CoffeeByType();
        }
        private void ShowTop3CoffeeByType()
        {
            string query = @"
        WITH RankedCoffees AS (
            SELECT
                Name,
                Weighgramm,
                Type,
                ROW_NUMBER() OVER (PARTITION BY Type ORDER BY Weighgramm DESC) AS rn
            FROM Coffee
        )
        SELECT Name, Weighgramm, Type
        FROM RankedCoffees
        WHERE rn <= 3";

            try
            {
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    SqlDataReader reader = cmd.ExecuteReader();
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    dataGridView1.DataSource = dt; 
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }
        /*private void coffeeWidht_Click(object sender, EventArgs e)
{
string query = "SELECT * FROM Coffee WHERE Weighgramm BETWEEN @MinWeight AND @MaxWeight";
try
{
using (SqlCommand cmd = new SqlCommand(query, connection))
{
cmd.Parameters.AddWithValue("@MinWeight", minWeight);
cmd.Parameters.AddWithValue("@MaxWeight", maxWeight);
SqlDataReader reader = cmd.ExecuteReader();
DataTable dt = new DataTable();
dt.Load(reader);
dataGridView1.DataSource = dt;
}
}
catch (Exception ex)
{
MessageBox.Show($"Ошибка: {ex.Message}");
}
}*/

        /*private void ShowCoffeeByCostPrice_Click(object sender, EventArgs e)
        {
            string query = "SELECT * FROM Coffee WHERE CostPrice BETWEEN @MinPrice AND @MaxPrice";
            try
            {
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@MinPrice", minPrice);
                    cmd.Parameters.AddWithValue("@MaxPrice", maxPrice);
                    SqlDataReader reader = cmd.ExecuteReader();
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }*/

    }
}

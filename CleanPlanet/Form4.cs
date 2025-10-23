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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace CleanPlanet
{
    public partial class Form4 : Form
    {
        private string connectionString = @"Data Source=localhost;Initial Catalog=ЧистаяПланета;Integrated Security=True";
        public Form4()
        {
            InitializeComponent();
            LoadServices();
            this.Text = "Расчет себестоимости услуги";
        }
        private void LoadServices()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "SELECT Id, ServiceName FROM Services";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    comboBox1.DataSource = dataTable;
                    comboBox1.DisplayMember = "ServiceName";
                    comboBox1.ValueMember = "Id";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки услуг: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue == null)
            {
                MessageBox.Show("Выберите услугу", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int serviceId = Convert.ToInt32(comboBox1.SelectedValue);
            decimal cost = CalculateServiceCost(serviceId);

            if (cost == -1)
            {
                MessageBox.Show("Не удалось рассчитать себестоимость. Проверьте данные в базе.", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                textBox1.Text = cost.ToString("F2");
                MessageBox.Show($"Себестоимость услуги: {cost:F2} руб.", "Результат",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private decimal CalculateServiceCost(int serviceId)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Получаем тип услуги
                    string serviceTypeQuery = "SELECT ServiceTypeId FROM Services WHERE Id = @ServiceId";
                    SqlCommand serviceTypeCmd = new SqlCommand(serviceTypeQuery, connection);
                    serviceTypeCmd.Parameters.AddWithValue("@ServiceId", serviceId);
                    object serviceTypeResult = serviceTypeCmd.ExecuteScalar();

                    if (serviceTypeResult == null) return -1;
                    int serviceTypeId = Convert.ToInt32(serviceTypeResult);

                    // Расчет стоимости материалов
                    decimal materialCost = 0;
                    string materialQuery = @"
                        SELECT SUM(m.CurrentPrice * smn.NormQuantity * (1 + m.OverusePercent))
                        FROM ServiceMaterialNorms smn
                        JOIN Materials m ON smn.MaterialId = m.Id
                        WHERE smn.ServiceId = @ServiceId";

                    SqlCommand materialCmd = new SqlCommand(materialQuery, connection);
                    materialCmd.Parameters.AddWithValue("@ServiceId", serviceId);
                    object materialResult = materialCmd.ExecuteScalar();

                    if (materialResult != DBNull.Value)
                    {
                        materialCost = Convert.ToDecimal(materialResult);
                    }

                    // Расчет трудозатрат
                    decimal laborCost = 0;
                    string laborQuery = @"
                        SELECT HoursRequired * HourlyRate 
                        FROM LaborCosts 
                        WHERE ServiceTypeId = @ServiceTypeId";

                    SqlCommand laborCmd = new SqlCommand(laborQuery, connection);
                    laborCmd.Parameters.AddWithValue("@ServiceTypeId", serviceTypeId);
                    object laborResult = laborCmd.ExecuteScalar();

                    if (laborResult != DBNull.Value)
                    {
                        laborCost = Convert.ToDecimal(laborResult);
                    }

                    return materialCost + laborCost;
                }
            }
            catch (Exception)
            {
                return -1;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

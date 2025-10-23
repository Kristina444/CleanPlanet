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
    public partial class Form5 : Form
    {
        private string connectionString = @"Data Source=localhost;Initial Catalog=ЧистаяПланета;Integrated Security=True";
        public Form5()
        {
            InitializeComponent();
            LoadServiceTypes();
            LoadMaterials();
            this.Text = "Расчет количества материалов";
        }

        private void LoadServiceTypes()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "SELECT Id, ServiceTypeName FROM ServiceTypes";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    comboBox1.DataSource = dataTable;
                    comboBox1.DisplayMember = "ServiceTypeName";
                    comboBox1.ValueMember = "Id";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки типов услуг: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadMaterials()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "SELECT Id, MaterialName FROM Materials";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    comboBox2.DataSource = dataTable;
                    comboBox2.DisplayMember = "MaterialName";
                    comboBox2.ValueMember = "Id";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки материалов: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue == null || comboBox2.SelectedValue == null)
            {
                MessageBox.Show("Выберите тип услуги и материал", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int serviceTypeId = Convert.ToInt32(comboBox1.SelectedValue);
            int materialId = Convert.ToInt32(comboBox2.SelectedValue);
            int serviceCount = (int)numericUpDown1.Value;
            double serviceParameter = (double)numericUpDown2.Value;

            int result = CalculateMaterialQuantity(serviceTypeId, materialId, serviceCount, serviceParameter);

            if (result == -1)
            {
                MessageBox.Show("Ошибка расчета. Проверьте введенные данные.", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                MessageBox.Show($"Необходимое количество материала: {result} ед.", "Результат расчета",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        // Метод расчета количества материала
        private int CalculateMaterialQuantity(int serviceTypeId, int materialId, int serviceCount, double serviceParameter)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Получаем коэффициент типа услуги
                    string serviceTypeQuery = "SELECT ComplexityCoefficient FROM ServiceTypes WHERE Id = @ServiceTypeId";
                    SqlCommand serviceTypeCmd = new SqlCommand(serviceTypeQuery, connection);
                    serviceTypeCmd.Parameters.AddWithValue("@ServiceTypeId", serviceTypeId);
                    object serviceTypeResult = serviceTypeCmd.ExecuteScalar();

                    if (serviceTypeResult == null) return -1;
                    double serviceCoefficient = Convert.ToDouble(serviceTypeResult);

                    // Получаем процент перерасхода материала
                    string materialQuery = "SELECT OverusePercent FROM Materials WHERE Id = @MaterialId";
                    SqlCommand materialCmd = new SqlCommand(materialQuery, connection);
                    materialCmd.Parameters.AddWithValue("@MaterialId", materialId);
                    object materialResult = materialCmd.ExecuteScalar();

                    if (materialResult == null) return -1;
                    double overusePercent = Convert.ToDouble(materialResult);

                    // Расчет: (параметры услуги * коэффициент услуги * количество услуг) * (1 + процент перерасхода)
                    double quantity = (serviceParameter * serviceCoefficient * serviceCount) * (1 + overusePercent);

                    return (int)Math.Ceiling(quantity); // Округляем вверх до целого числа
                }
            }
            catch (Exception)
            {
                return -1;
            }
        }

        private void Form5_Load(object sender, EventArgs e)
        {

        }
    }
}

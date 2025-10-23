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
using System.Xml.Linq;

namespace CleanPlanet
{
    public partial class Form3 : Form
    {
        private string connectionString = @"Data Source=localhost;Initial Catalog=ЧистаяПланета;Integrated Security=True";
        private int partnerId;
        private string partnerName;
        public Form3(int id, string name)
        {
            InitializeComponent();
            partnerId = id;
            partnerName = name;
            this.Text = $"История услуг - {partnerName}";
            LoadServiceHistory();
        }
        private void LoadServiceHistory()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"
                        SELECT 
                            s.ServiceName,
                            psh.ServiceCount,
                            psh.ExecutionDate,
                            psh.TotalCost
                        FROM PartnerServiceHistory psh
                        JOIN Services s ON psh.ServiceId = s.Id
                        WHERE psh.PartnerId = @PartnerId
                        ORDER BY psh.ExecutionDate DESC";

                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@PartnerId", partnerId);

                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    dataGridView1.DataSource = dataTable;
                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки истории услуг: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}

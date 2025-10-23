using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CleanPlanet
{
    public partial class Form1 : Form
    {
        private string connectionString = @"Data Source=localhost;Initial Catalog=ЧистаяПланета;Integrated Security=True";
        public Form1()
        {
            InitializeComponent();
            LoadPartners();
        }
        private void LoadPartners()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"
                        SELECT 
                            p.Id,
                            p.PartnerName,
                            pt.PartnerTypeName,
                            p.DirectorName,
                            p.Rating,
                            p.Phone,
                            p.Email
                        FROM Partners p
                        JOIN PartnerTypes pt ON p.PartnerTypeId = pt.Id
                        ORDER BY p.Rating DESC";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    dataGridView1.DataSource = dataTable;
                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form2 addForm = new Form2();
            if (addForm.ShowDialog() == DialogResult.OK)
            {
                LoadPartners();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                int partnerId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["Id"].Value);
                Form2 editForm = new Form2(partnerId);
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    LoadPartners();
                }
            }
            else
            {
                MessageBox.Show("Выберите партнера для редактирования", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                int partnerId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["Id"].Value);
                string partnerName = dataGridView1.CurrentRow.Cells["PartnerName"].Value.ToString();

                Form3 historyForm = new Form3(partnerId, partnerName);
                historyForm.ShowDialog();
            }
            else
            {
                MessageBox.Show("Выберите партнера для просмотра истории", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form4 costForm = new Form4();
            costForm.ShowDialog();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Form5 materialForm = new Form5();
            materialForm.ShowDialog();
        }
    }
}

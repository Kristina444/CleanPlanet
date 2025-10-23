using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace CleanPlanet
{
    public partial class Form2 : Form
    {
        private string connectionString = @"Data Source=localhost;Initial Catalog=ЧистаяПланета;Integrated Security=True";
        private int? partnerId = null;
        public Form2()
        {
            InitializeComponent();
            LoadPartnerTypes();
            this.Text = "Добавление партнера";
        }
        public Form2(int id) : this()
        {
            partnerId = id;
            this.Text = "Редактирование партнера";
            LoadPartnerData();

        }
        private void LoadPartnerTypes()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "SELECT Id, PartnerTypeName FROM PartnerTypes";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    comboBox1.DataSource = dataTable;
                    comboBox1.DisplayMember = "PartnerTypeName";
                    comboBox1.ValueMember = "Id";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки типов партнеров: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadPartnerData()
        {
            if (!partnerId.HasValue) return;

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "SELECT * FROM Partners WHERE Id = @Id";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@Id", partnerId.Value);

                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();

                    if (reader.Read())
                    {
                        textBox1.Text = reader["PartnerName"].ToString();
                        comboBox1.SelectedValue = reader["PartnerTypeId"];
                        textBox2.Text = reader["DirectorName"].ToString();
                        textBox3.Text = reader["Email"].ToString();
                        textBox4.Text = reader["Phone"].ToString();
                        textBox5.Text = reader["LegalAddress"].ToString();
                        textBox6.Text = reader["INN"].ToString();
                        numericUpDown1.Value = Convert.ToInt32(reader["Rating"]);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных партнера: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (ValidateData())
            {
                try
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        SqlCommand command;

                        if (partnerId == null)
                        {
                            command = new SqlCommand(@"
                                INSERT INTO Partners (PartnerTypeId, PartnerName, DirectorName, Email, Phone, LegalAddress, INN, Rating)
                                VALUES (@PartnerTypeId, @PartnerName, @DirectorName, @Email, @Phone, @LegalAddress, @INN, @Rating)", connection);
                        }
                        else
                        {
                            command = new SqlCommand(@"
                                UPDATE Partners SET 
                                    PartnerTypeId = @PartnerTypeId,
                                    PartnerName = @PartnerName,
                                    DirectorName = @DirectorName,
                                    Email = @Email,
                                    Phone = @Phone,
                                    LegalAddress = @LegalAddress,
                                    INN = @INN,
                                    Rating = @Rating
                                WHERE Id = @Id", connection);
                            command.Parameters.AddWithValue("@Id", partnerId.Value);
                        }

                        command.Parameters.AddWithValue("@PartnerTypeId", comboBox1.SelectedValue);
                        command.Parameters.AddWithValue("@PartnerName", textBox1.Text);
                        command.Parameters.AddWithValue("@DirectorName", textBox2.Text);
                        command.Parameters.AddWithValue("@Email", textBox3.Text);
                        command.Parameters.AddWithValue("@Phone", textBox4.Text);
                        command.Parameters.AddWithValue("@LegalAddress", textBox5.Text);
                        command.Parameters.AddWithValue("@INN", textBox6.Text);
                        command.Parameters.AddWithValue("@Rating", (int)numericUpDown1.Value);

                        command.ExecuteNonQuery();

                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private bool ValidateData()
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Введите наименование партнера", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (numericUpDown1.Value < 1 || numericUpDown1.Value > 10)
            {
                MessageBox.Show("Рейтинг должен быть от 1 до 10", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}

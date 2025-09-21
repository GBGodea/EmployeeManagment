using System;
using System.Configuration;
using System.Windows.Forms;
using EmployeeManager.DataAccess;

namespace EmployeeManager.Forms
{
    public partial class ConnectionForm : Form
    {
        public string ConnectionString { get; private set; }

        public ConnectionForm()
        {
            InitializeComponent();
            LoadDefaultSettings();
        }

        private void LoadDefaultSettings()
        {
            var defaultConnection = ConfigurationManager.ConnectionStrings["DefaultConnection"]?.ConnectionString;
            if (!string.IsNullOrEmpty(defaultConnection))
            {
                connectionStringTextBox.Text = defaultConnection;
            }
        }

        private void testConnectionButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(connectionStringTextBox.Text))
            {
                MessageBox.Show("Пожалуйста, введите строку подключения.", "Ошибка", 
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var db = new DatabaseConnection(connectionStringTextBox.Text);
                if (db.TestConnection())
                {
                    MessageBox.Show("Соединение установлено успешно!", "Успех", 
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Не удалось подключиться к базе данных.", "Ошибка", 
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения: {ex.Message}", "Ошибка", 
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void connectButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(connectionStringTextBox.Text))
            {
                MessageBox.Show("Пожалуйста, введите строку подключения.", "Ошибка", 
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var db = new DatabaseConnection(connectionStringTextBox.Text);
                if (db.TestConnection())
                {
                    ConnectionString = connectionStringTextBox.Text;
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    MessageBox.Show("Не удалось подключиться к базе данных.", "Ошибка", 
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения: {ex.Message}", "Ошибка", 
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}

using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Apteka_prilocheniye
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private void moveToAuthClick(object sender, RoutedEventArgs e)
        {
            Window1 registrationWindow = new Window1();
            registrationWindow.Show();
            this.Close();
        }

        private void Zaregistrirovatca_click(object sender, RoutedEventArgs e)
        {
            string con = "data source=stud-mssql.sttec.yar.ru,38325;initial catalog=user61_db;user id=user61_db;password=user61;trustservercertificate=True;MultipleActiveResultSets=True;App=EntityFramework"; // ВАША СТРОКА В КАВЫЧКАХ
            try
            {
                // SQL запрос для вставки данных
                string insertCommand = @"INSERT INTO client1 (ima, telefon, Login, Parol, Date_rochdeniya) 
                                       VALUES (@ima, @telefon, @Login, @Parol, @Date_rochdeniya)";

                using (SqlConnection connection = new SqlConnection(con))
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(insertCommand, connection))
                    {
                        command.Parameters.AddWithValue("@Login", Login.Text.Trim());
                        command.Parameters.AddWithValue("@Parol", Password.Password);
                        command.Parameters.AddWithValue("@ima", Imya.Text.Trim());
                        command.Parameters.AddWithValue("@telefon", Phone.Text.Trim());
                        command.Parameters.AddWithValue("@Date_rochdeniya", Data_rochdeniya.SelectedDate.Value);

                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Регистрация прошла успешно!");
                        }
                        else
                        {
                            MessageBox.Show("Ошибка при регистрации");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка регистрации: {ex.Message}");
            }
        }
    }
}

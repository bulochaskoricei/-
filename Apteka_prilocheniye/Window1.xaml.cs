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
using System.Windows.Shapes;

namespace Apteka_prilocheniye
{
    /// <summary>
    /// Interaction logic for Window1.xaml
    /// </summary>
    public partial class Window1 : Window
    {
        public Window1()
        {
            InitializeComponent();
        }


        private void Auth_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }

        private void Regis_Click(object sender, RoutedEventArgs e)
        {
            string con = "data source=stud-mssql.sttec.yar.ru,38325;initial catalog=user61_db;user id=user61_db;password=user61;trustservercertificate=True;MultipleActiveResultSets=True;App=EntityFramework"; // ВАША СТРОКА В КАВЫЧКАХ

            try
            {
                using (SqlConnection conConnection = new SqlConnection(con))
                {
                    // Параметризованный запрос для защиты от SQL-инъекций
                    string command = "SELECT Login, Parol FROM client1 WHERE Login = @Login AND Parol = @Password";

                    using (SqlCommand sqlCommand = new SqlCommand(command, conConnection))
                    {
                        // Добавляем параметры
                        sqlCommand.Parameters.AddWithValue("@Login", Login.Text);
                        sqlCommand.Parameters.AddWithValue("@Password", Pasvord.Password);

                        conConnection.Open();

                        using (SqlDataReader reader = sqlCommand.ExecuteReader())
                        {
                            string log = "";
                            string pass = "";
                            bool userFound = false;

                            while (reader.Read())
                            {
                                log = reader.GetString(0);
                                pass = reader.GetString(1);
                                userFound = true;
                            }

                            if (userFound && Login.Text == log && Pasvord.Password == pass)
                            {
                                    MessageBox.Show("Авторизация успешна!");
                                    Window2 ADMWindow = new Window2();
                                    ADMWindow.Show();
                                    this.Close();
                            }
                            else
                            {
                                MessageBox.Show("Неверный логин или пароль");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка авторизации: {ex.Message}");
            }
        }
    }
}
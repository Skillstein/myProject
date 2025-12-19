using myProject.MVVM;
using myProject.Services;
using myProject.XAMLL;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace myProject
{
    public partial class MainWindow : Window
    {
        public MainViewModel ViewModel { get; }

        public MainWindow()
        {
            try
            {
                var db = new DbService(DbConn.ConnectionString);

                var users = db.Select<User>("SELECT * FROM Users");

                if (users.Count == 0)
                {
                    var parameters = new Dictionary<string, object>
                    {
                        ["login"] = "admin",
                        ["password"] = "admin",
                        ["registrationDate"] = DateTime.Now.Date, // текущая дата
                        ["surname"] = "admin",
                        ["name"] = "admin",
                        ["phone"] = "admin"
                    };

                    // SQL-запрос
                    string sql = @"
INSERT INTO [qwe].[dbo].[Users] (Login, Password, RegistrationDate, Surname, Name, Phone)
VALUES (@login, @password, @registrationDate, @surname, @name, @phone)";

                    // Выполняем через Execute
                    db.Execute(sql, parameters);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            InitializeComponent();

            // Инициализация DataContext в конструкторе
            ViewModel = new MainViewModel();
            DataContext = ViewModel;

            var vm = (MainViewModel)DataContext;

            PasswordBoxLogin.PasswordChanged += (s, e) =>
                vm.Password = PasswordBoxLogin.Password;

            RegPasswordBox1.PasswordChanged += (s, e) =>
                vm.Password = RegPasswordBox1.Password;

            RegPasswordBox2.PasswordChanged += (s, e) =>
                vm.RepeatPassword = RegPasswordBox2.Password;

            var qwe = new AdminPanelWindow();
            qwe.Show();
        }
    }
}
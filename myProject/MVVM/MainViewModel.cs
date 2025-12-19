using myProject.Services;
using myProject.XAMLL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Common;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace myProject.MVVM
{
    public class MainViewModel : INotifyPropertyChanged
     {
         private string _login;
         private string _password;
         private string _repeatPassword;
         private string _captchaInput;
         private BitmapSource _captchaImage;
         private string _captchaCode;
         private string _result;


         public string Login
         {
             get => _login;
             set { _login = value; OnPropertyChanged(); }
         }


         public string Password
         {
             get => _password;
             set { _password = value; OnPropertyChanged(); }
         }


         public string RepeatPassword
         {
             get => _repeatPassword;
             set { _repeatPassword = value; OnPropertyChanged(); }
         }


         public string CaptchaInput
         {
             get => _captchaInput;
             set { _captchaInput = value; OnPropertyChanged(); }
         }


         public BitmapSource CaptchaImage
         {
             get => _captchaImage;
             set { _captchaImage = value; OnPropertyChanged(); }
         }


         public string Result
         {
             get => _result;
             set { _result = value; OnPropertyChanged(); }
         }


         public ICommand RefreshCaptchaCommand { get; }
         public ICommand LoginCommand { get; }
         public ICommand RegisterCommand { get; }


         public MainViewModel()
         {
             RefreshCaptcha();
             RefreshCaptchaCommand = new RelayCommand(_ => RefreshCaptcha());
             LoginCommand = new RelayCommand(_ => DoLogin());
             RegisterCommand = new RelayCommand(_ => DoRegister());
         }


         private void RefreshCaptcha()
         {
             CaptchaImage = Captcha.Generate(out _captchaCode);
             CaptchaInput = string.Empty;
         }


         private void DoLogin()
         {
             var db = new DbService(DbConn.ConnectionString);

             var user = db.Select<User>(@"SELECT [Id]
                       ,[Login]
                       ,[Password]
                       ,[RegistrationDate]
                       ,[Surname]
                       ,[Name]
                       ,[Phone]
                   FROM [qwe].[dbo].[Users] WHERE Login = @login
                 ", new Dictionary<string, object> { ["login"] = Login }).First();

             if (Password != user.Password)
             {
                 Result = "Пароль не верный";
                 return;
             }

             if (Captcha.Check(CaptchaInput))
             {
                 var window = new AdminPanelWindow();
                 window.Show();
                 Result = "Вход выполнен (демо)";
             }

             else
                 Result = "Неверная капча!";
             RefreshCaptcha();
         }

         private void DoRegister()
         {
             var db = new DbService(DbConn.ConnectionString);

             var user = db.Select<User>(@"SELECT [Id]
                       ,[Login]
                       ,[Password]
                       ,[RegistrationDate]
                       ,[Surname]
                       ,[Name]
                       ,[Phone]
                   FROM [qwe].[dbo].[Users] WHERE Login = @login
                 ", new Dictionary<string, object> { ["login"] = Login }).FirstOrDefault();

             if (user != null)
             {
                 Result = "Логин занят";
                 return;
             }

             if (Password != user.Password)
             {
                 Result = "Пароль не верный";
                 return;
             }

             if (Password != RepeatPassword)
             {
                 Result = "Пароли не совпадают!";
                 return;
             }


             if (Captcha.Check(CaptchaInput))
                 Result = "Регистрация успешна (демо)";
             else
                 Result = "Неверная капча!";
             RefreshCaptcha();
         }


         public event PropertyChangedEventHandler PropertyChanged;
         private void OnPropertyChanged([CallerMemberName] string name = null) =>
         PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
     }
}

using myProject.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data.Common;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace myProject.MVVM
{
    public class AdministratorPanelViewModel : INotifyPropertyChanged
    {
        public RelayCommand EditCommand { get; }
        public ICommand DeleteCommand { get; }

        private ObservableCollection<User> _users;
        public ObservableCollection<User> Users
        {
            get => _users;
            set { _users = value; OnPropertyChanged(); }
        }

        public AdministratorPanelViewModel()
        {
            var db = new DbService(DbConn.ConnectionString);
            var list = db.Select<User>("SELECT * FROM Users");
            Users = new ObservableCollection<User>(list);
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}

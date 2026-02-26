using GalaSoft.MvvmLight;
using SqlSugar;

namespace MvvmLightDemo.Models
{
    [SugarTable("User")]
    public class User : ObservableObject
    {
        private int userId;
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public int UserId
        {
            get { return userId; }
            set { userId = value; RaisePropertyChanged(); }
        }

        private string account;
        public string Account
        {
            get { return account; }
            set { account = value; RaisePropertyChanged(); }
        }

        private string password;
        public string Password
        {
            get { return password; }
            set { password = value; RaisePropertyChanged(); }
        }

    }
}

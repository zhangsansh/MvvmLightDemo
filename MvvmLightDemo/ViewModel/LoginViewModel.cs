using GalaSoft.MvvmLight;
using GalaSoft.MvvmLight.Command;
using MvvmLightDemo.Helpers;
using MvvmLightDemo.Models;
using MvvmLightDemo.Models.DTO;
using MvvmLightDemo.Services;
using SqlSugar;
using System;
using System.Windows;
using System.Windows.Media.Animation;

namespace MvvmLightDemo.ViewModel
{
    public class LoginViewModel : ViewModelBase
    {
        private readonly IService<User, ViewUser> service;
        public LoginViewModel(IService<User, ViewUser> service)
        {
            this.service = service;
        }

        private string account = "admin";
        public string Account
        {
            get { return account; }
            set { account = value; RaisePropertyChanged(); }
        }

        private string password = "123456";

        public string Password
        {
            get { return password; }
            set { password = value; RaisePropertyChanged(); }
        }


        public RelayCommand LoginCommand
        {
            get
            {
                return new RelayCommand(() =>
                {
                    // 1。登录
                    var exp = Expressionable.Create<ViewUser>();
                    exp.And(u => u.Account == Account);
                    exp.And(u => u.Password == Password);
                    var list = service.GetList(exp);
                    if (list.Count != 1)
                    {
                        MessageBox.Show("账号密码错误，或账号密码重复！", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    LoginInfo.CurrentUser = list[0];

                    // 2。隐藏登录窗体
                    // 隐藏登录窗体，原因：登录窗体是应用程序的第一个窗体，如果关闭，应用程序也关闭了。
                    //如下代码错误：原因：此处实例化的Login窗体，不是App.xaml中启动Login窗体。
                    /*string loginFullNamespace = "MvvmLightDemo.Views.Login";
                    // 得到Login窗体的类型，目的是创建Login窗体实例时使用。
                    Type type1 = Type.GetType(loginFullNamespace);
                    //创建Login实例时使用
                    var loginWindow = (Window)Activator.CreateInstance(type1);
                    loginWindow.Hide();*/

                    // 想办法：如何拿到App.xaml启动，打开的Login窗体呢？
                    Application.Current.MainWindow.Hide();

                    // 3。打开主窗体
                    string mainFullNamespace = "MvvmLightDemo.Views.Main";
                    // 得到Main窗体的类型，目的是创建Main窗体实例时使用。
                    Type type = Type.GetType(mainFullNamespace);
                    //创建Main实例时使用
                    var mainWindow = (Window)Activator.CreateInstance(type);
                    mainWindow.ShowDialog();
                });
            }
        }

    }
}

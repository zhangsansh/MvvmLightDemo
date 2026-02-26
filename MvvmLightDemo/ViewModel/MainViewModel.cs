using GalaSoft.MvvmLight;
using GalaSoft.MvvmLight.Command;
using MvvmLightDemo.Helpers;
using MvvmLightDemo.Services;
using System;
using System.Diagnostics;
using System.Timers;
using System.Windows;
using System.Windows.Controls;

namespace MvvmLightDemo.ViewModel
{
    // 继承链：XXXViewModel继承ViewModelBase，ViewModelBase继承ObservableObject
    public class MainViewModel : ViewModelBase
    {
        private Timer timer = new Timer();
        public MainViewModel()
        {
            timer.Interval = 1000;
            timer.Elapsed += Timer_Elapsed;
            timer.Start();
        }

        private void Timer_Elapsed(object sender, ElapsedEventArgs e)
        {
            Title = "博客系统---" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + $" {DateTime.Now.ToString("dddd")}";
        }

        public RelayCommand UnloadedCommand
        {
            get
            {
                return new RelayCommand(() =>
                {
                    // 把后台隐藏的Login窗体关闭，由于登录窗体是应用程序启动时的第一个窗体，它关闭了，应用程序也退出了。
                    Application.Current.MainWindow.Close();
                    // 或者直接把应用程序退出也行。
                    //Application.Current.Shutdown();

                    timer.Stop();
                });
            }
        }

        private string account = LoginInfo.CurrentUser.Account;
        public string Account
        {
            get { return account; }
            set
            {
                if (account != value)
                {
                    account = value;
                    RaisePropertyChanged();
                }
            }
        }

        private string title = "博客系统---" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + $" {DateTime.Now.ToString("dddd")}";
        public string Title
        {
            get { return title; }
            set
            {
                if (title != value)
                {
                    title = value;
                    RaisePropertyChanged();
                }
            }
        }

        private UserControl page;
        public UserControl Page
        {
            get { return page; }
            set
            {
                if (page != value)
                {
                    page = value;
                    RaisePropertyChanged();
                }
            }
        }

        public RelayCommand<string> OpenPageCommand
        {
            get
            {
                return new RelayCommand<string>((pageName) =>
                {
                    var type = Type.GetType($"MvvmLightDemo.Views.UserControls.{pageName}");
                    var openPage = (UserControl)Activator.CreateInstance(type);
                    Page = openPage;
                });
            }
        }

        public RelayCommand LogoutCommand
        {
            get
            {
                return new RelayCommand(() =>
                {
                    // 获取当前应用程序的路径
                    string appPath = System.Reflection.Assembly.GetEntryAssembly().Location;
                    // 关闭当前应用程序
                    Application.Current.Shutdown();
                    // 启动新的应用程序实例
                    Process.Start(appPath);
                });
            }
        }


    }
}
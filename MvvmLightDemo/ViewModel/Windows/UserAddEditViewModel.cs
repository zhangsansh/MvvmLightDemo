using GalaSoft.MvvmLight;
using GalaSoft.MvvmLight.Command;
using MvvmLightDemo.Models;
using MvvmLightDemo.Models.DTO;
using MvvmLightDemo.Services;
using SqlSugar;
using System.Windows;

namespace MvvmLightDemo.ViewModel.Windows
{
    public class UserAddEditViewModel : ViewModelBase
    {
        private readonly IService<User, ViewUser> service;
        private readonly Window win;
        private readonly int editId;

        public UserAddEditViewModel(IService<User, ViewUser> service, Window win, int editId)
        {
            this.service = service;
            this.win = win;
            this.editId = editId;

            if (editId > 0)
            {
                WindowTitle = "编辑";
                ButtonText = "保存";
                User = service.GetModel(editId);
            }
            else
            {
                WindowTitle = "添加";
                ButtonText = "添加";
                User = new User();
            }
        }

        private string windowTitle = "添加";
        public string WindowTitle
        {
            get { return windowTitle; }
            set { windowTitle = value; RaisePropertyChanged(); }
        }

        private string buttonText = "添加";
        public string ButtonText
        {
            get { return buttonText; }
            set { buttonText = value; RaisePropertyChanged(); }
        }

        private User user;
        public User User
        {
            get { return user; }
            set { user = value; RaisePropertyChanged(); }
        }

        public RelayCommand SaveCommand
        {
            get
            {
                return new RelayCommand(() =>
                {
                    #region 公共校验
                    if (string.IsNullOrWhiteSpace(User.Account))
                    {
                        MessageBox.Show("账号不能为空！", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    if (string.IsNullOrWhiteSpace(User.Password))
                    {
                        MessageBox.Show("密码不能为空！", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    #endregion

                    if (editId > 0)
                    {
                        var exp = Expressionable.Create<ViewUser>();
                        exp.And(u => u.Account == User.Account);
                        exp.And(u => u.UserId != User.UserId);

                        var list = service.GetList(exp);
                        if (list.Count != 0)
                        {
                            MessageBox.Show("账号和其他账号重复！", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }

                        if (!service.Update(User))
                        {
                            MessageBox.Show("保存失败！请联系管理员！", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }
                    }
                    else
                    {
                        var exp = Expressionable.Create<ViewUser>();
                        exp.And(u => u.Account == User.Account);
                        var list = service.GetList(exp);
                        if (list.Count != 0)
                        {
                            MessageBox.Show("账号已存在！", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }

                        if (!service.Add(User))
                        {
                            MessageBox.Show("保存失败！请联系管理员！", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }
                    }
                    win.DialogResult = true;
                });
            }
        }
    }
}

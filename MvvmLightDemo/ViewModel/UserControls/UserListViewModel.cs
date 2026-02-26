using GalaSoft.MvvmLight;
using GalaSoft.MvvmLight.Command;
using MvvmLightDemo.Models;
using MvvmLightDemo.Models.DTO;
using MvvmLightDemo.Services;
using MvvmLightDemo.UserControls;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace MvvmLightDemo.ViewModel.UserControls
{
    public class UserListViewModel : ViewModelBase
    {
        private readonly IService<User, ViewUser> service;
        private readonly UCPager ucPager;

        public UserListViewModel(IService<User, ViewUser> service, UserControl win)
        {
            this.service = service;
            ucPager = (UCPager)win.FindName("ucPage1");
        }

        private int totalPage = 0;
        public int TotalPage
        {
            get { return totalPage; }
            set
            {
                if (totalPage != value)
                {
                    totalPage = value;
                    RaisePropertyChanged();
                }
            }
        }

        private string account = string.Empty;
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

        private List<ViewUser> users;
        public List<ViewUser> Users
        {
            get { return users; }
            set
            {
                if (users != value)
                {
                    users = value;
                    RaisePropertyChanged();
                }
            }
        }

        public RelayCommand SearchCommand
        {
            get
            {
                return new RelayCommand(() =>
                {
                    ucPager.Page = 1;
                });
            }
        }

        public RelayCommand PageChangedCommand
        {
            get
            {
                return new RelayCommand(() =>
                {
                    GetUsers();
                });
            }
        }

        private void GetUsers()
        {
            int totalCount = 0;
            var exp = Expressionable.Create<ViewUser>();
            exp.AndIF(!string.IsNullOrWhiteSpace(Account), it => it.Account.Contains(Account));

            Users = service.GetListByPage(exp, ucPager.Page, ucPager.PageSize, ref totalCount);

            TotalPage = totalCount % ucPager.PageSize == 0 ? totalCount / ucPager.PageSize : totalCount / ucPager.PageSize + 1;
            ucPager.TotalPage = TotalPage;
        }

        public RelayCommand<object> AddEditCommand
        {
            get
            {
                return new RelayCommand<object>((editId) =>
                {
                    int id = int.Parse(editId.ToString());
                    Type type = Type.GetType("MvvmLightDemo.Views.Windows.UserAddEdit");
                    var userAddEdit = (Window)Activator.CreateInstance(type, id);
                    if (userAddEdit.ShowDialog() == true)
                    {
                        GetUsers();
                    }
                });
            }
        }

        public RelayCommand<object> DeleteCommand
        {
            get
            {
                return new RelayCommand<object>((deleteId) =>
                {
                    int id = int.Parse(deleteId.ToString());
                    MessageBoxResult mbr = MessageBox.Show("你确实要删除此条数据吗？", "确认", MessageBoxButton.YesNo, MessageBoxImage.Question);
                    if (mbr != MessageBoxResult.Yes) return;

                    if (service.Delete(id))
                    {
                        GetUsers();
                    }
                });
            }
        }
    }
}

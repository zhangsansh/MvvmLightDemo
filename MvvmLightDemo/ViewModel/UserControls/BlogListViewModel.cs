using GalaSoft.MvvmLight;
using GalaSoft.MvvmLight.Command;
using GalaSoft.MvvmLight.Messaging;
using MvvmLightDemo.Models;
using MvvmLightDemo.Models.DTO;
using MvvmLightDemo.Services;
using MvvmLightDemo.UserControls;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows;

namespace MvvmLightDemo.ViewModel.UserControls
{
    public class BlogListViewModel : ViewModelBase
    {
        private readonly IService<Blog, ViewBlog> service;
        private readonly UCPager ucPager;

        public BlogListViewModel(IService<Blog, ViewBlog> service, UserControl win)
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

        private string blogTitle = string.Empty;
        public string BlogTitle
        {
            get { return blogTitle; }
            set
            {
                if (blogTitle != value)
                {
                    blogTitle = value;
                    RaisePropertyChanged();
                }
            }
        }

        private List<ViewBlog> blogs;
        public List<ViewBlog> Blogs
        {
            get { return blogs; }
            set
            {
                if (blogs != value)
                {
                    blogs = value;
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
                    GetBlogs();
                });
            }
        }

        private void GetBlogs()
        {
            int totalCount = 0;
            var exp = Expressionable.Create<ViewBlog>();
            exp.AndIF(!string.IsNullOrWhiteSpace(BlogTitle), it => it.BlogTitle.Contains(BlogTitle));

            Blogs = service.GetListByPage(exp, ucPager.Page, ucPager.PageSize, ref totalCount);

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
                    Type type = Type.GetType("MvvmLightDemo.Views.Windows.BlogAddEdit");
                    var blogAddEdit = (Window)Activator.CreateInstance(type, id);
                    if (blogAddEdit.ShowDialog() == true)
                    {
                        GetBlogs();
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
                        GetBlogs();
                    }
                });
            }
        }
    }
}

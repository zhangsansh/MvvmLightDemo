using CommonServiceLocator;
using GalaSoft.MvvmLight.Ioc;
using MvvmLightDemo.Models;
using MvvmLightDemo.Models.DTO;
using MvvmLightDemo.Services;
using MvvmLightDemo.ViewModel.UserControls;
using MvvmLightDemo.ViewModel.Windows;
using MvvmLightDemo.Views.UserControls;

namespace MvvmLightDemo.ViewModel
{
    /// <summary>
    /// This class contains static references to all the view models in the
    /// application and provides an entry point for the bindings.
    /// ViewModelLocator 视图模型定位器，帮且每个xaml文档去找到它们对应的ViewModel
    /// ViewModelLocator如何定位ViewModel的？
    /// 1。先把某个ViewModel“扔”到 SimpleIoc容器，ViewModel控件权就交给了SimpleIoc容器管理
    /// 2。SimpleIoc容器将来帮View去找到对应的ViewModel时，会在SimpleIoc容器找。
    /// </summary>
    public class ViewModelLocator
    {
        /// <summary>
        /// Initializes a new instance of the ViewModelLocator class.
        /// </summary>
        public ViewModelLocator()
        {
            // ServiceLocator服务定位器，主要定位ViewModel，它原来的类库 Microsoft.Practices.ServiceLocation，现在项目中默认没有安装此类库，说明mvvmlight框架不再推荐使用此类库，推荐CommonServiceLocator.

            // SimpleIoc是一个简单的Ioc容器，提供一个管理各种对象的容器，只要把对象放到此容器中，此容器就可以控制对象了。
            // 解放了开发者双手，让开发者只关注业务逻辑，不再关注对象管理。
            // 所以放到此容器中的对象，对象的控制权就发生转变。
            // 把对象放到容器中的过程：称为注册
            ServiceLocator.SetLocatorProvider(() => SimpleIoc.Default);

            ////if (ViewModelBase.IsInDesignModeStatic)
            ////{
            ////    // Create design time view services and models
            ////    SimpleIoc.Default.Register<IDataService, DesignDataService>();
            ////}
            ////else
            ////{
            ////    // Create run time view services and models
            ////    SimpleIoc.Default.Register<IDataService, DataService>();
            ////}

            // 注册登录窗体和主窗体的ViewModel
            SimpleIoc.Default.Register<MainViewModel>();
            SimpleIoc.Default.Register<LoginViewModel>();
            // 注册用户列表和博客列表两个用户控件的ViewModel
            SimpleIoc.Default.Register<UserListViewModel>();
            SimpleIoc.Default.Register<BlogListViewModel>();
            // 注册用户添加或编辑 和 博客的添加或编辑窗体的ViewModel
            SimpleIoc.Default.Register<UserAddEditViewModel>();
            SimpleIoc.Default.Register<BlogAddEditViewModel>();

            // 将来要把每个xaml文档的ViewModel注册到Ioc容器。
            // 建议：一定先注册，再从容器拿
            // SimpleIoc容器中可以注册各种服务：MainViewModel视图模型服务， 数据库访问服务IService，记录日志等
            // 注册数据库访问服务
            // IService<User,ViewUser>服务接口    UserService服务
            SimpleIoc.Default.Register<IService<User, ViewUser>, UserService>();
            SimpleIoc.Default.Register<IService<Blog, ViewBlog>, BlogService>();

            SimpleIoc.Default.Register<BlogList>();
        }

        // 从容器中拿对象
        public MainViewModel Main
        {
            get
            {
                return ServiceLocator.Current.GetInstance<MainViewModel>();
            }
        }

        public LoginViewModel Login
        {
            get
            {
                return ServiceLocator.Current.GetInstance<LoginViewModel>();
            }
        }

        public UserListViewModel UserList
        {
            get
            {
                return ServiceLocator.Current.GetInstance<UserListViewModel>();
            }
        }

        public BlogListViewModel BlogList
        {
            get
            {
                return ServiceLocator.Current.GetInstance<BlogListViewModel>();
            }
        }

        public UserAddEditViewModel UserAddEdit
        {
            get
            {
                return ServiceLocator.Current.GetInstance<UserAddEditViewModel>();
            }
        }

        public BlogAddEditViewModel BlogAddEdit
        {
            get
            {
                return ServiceLocator.Current.GetInstance<BlogAddEditViewModel>();
            }
        }


        public BlogList BlogListWindow
        {
            get
            {
                return ServiceLocator.Current.GetInstance<BlogList>();
            }
        }

        // 清理，一些不再使用的对象，做一些清理动作。
        public static void Cleanup()
        {
            // TODO Clear the ViewModels
        }
    }
}
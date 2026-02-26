using MvvmLightDemo.Services;
using MvvmLightDemo.ViewModel.UserControls;
using System.Windows.Controls;

namespace MvvmLightDemo.Views.UserControls
{
    /// <summary>
    /// BlogList.xaml 的交互逻辑
    /// </summary>
    public partial class BlogList : UserControl
    {
        public BlogList()
        {
            InitializeComponent();
            this.DataContext = new BlogListViewModel(new BlogService(), this);
        }
    }
}

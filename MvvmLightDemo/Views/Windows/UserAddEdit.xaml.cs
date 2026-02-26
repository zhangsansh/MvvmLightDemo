using MvvmLightDemo.Services;
using MvvmLightDemo.ViewModel.Windows;
using System.Windows;

namespace MvvmLightDemo.Views.Windows
{
    /// <summary>
    /// UserAddEdit.xaml 的交互逻辑
    /// </summary>
    public partial class UserAddEdit : Window
    {
        public UserAddEdit(int editId)
        {
            InitializeComponent();
            this.DataContext = new UserAddEditViewModel(new UserService(), this, editId);
        }
    }
}

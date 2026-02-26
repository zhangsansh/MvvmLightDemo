using GalaSoft.MvvmLight;
using GalaSoft.MvvmLight.Command;
using MvvmLightDemo.Models;
using MvvmLightDemo.Models.DTO;
using MvvmLightDemo.Services;
using SqlSugar;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Markup;

namespace MvvmLightDemo.ViewModel.Windows
{
    public class BlogAddEditViewModel : ViewModelBase
    {
        private readonly IService<Blog, ViewBlog> service;
        private readonly Window win;
        private readonly int editId;

        public BlogAddEditViewModel(IService<Blog, ViewBlog> service, Window win, int editId)
        {
            this.service = service;
            this.win = win;
            this.editId = editId;

            if (editId > 0)
            {
                WindowTitle = "编辑";
                ButtonText = "保存";
                Blog = service.GetModel(editId);
                try
                {
                    byte[] buffer = Encoding.UTF8.GetBytes(Blog.BlogContent);
                    Stream s = new MemoryStream(buffer);
                    FlowDocument doc = XamlReader.Load(s) as FlowDocument;
                    s.Close();
                    Document = doc;
                }
                catch
                {

                }
            }
            else
            {
                WindowTitle = "添加";
                ButtonText = "添加";
                Blog = new Blog();
                Document = new FlowDocument();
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

        private Blog blog;
        public Blog Blog
        {
            get { return blog; }
            set { blog = value; RaisePropertyChanged(); }
        }

        private FlowDocument document = new FlowDocument();
        public FlowDocument Document
        {
            get { return document; }
            set
            {
                document = value;
                RaisePropertyChanged();
            }
        }

        public RelayCommand SaveCommand
        {
            get
            {
                return new RelayCommand(() =>
                {
                    try
                    {
                        // 把FlowDocument类型的数据，写入流中。目的：从流中读取字节数组 
                        Stream s = new MemoryStream();
                        XamlWriter.Save(Document, s);

                        // 从流中读取字节数组
                        byte[] data = new byte[s.Length];
                        s.Position = 0;
                        s.Read(data, 0, data.Length);
                        s.Close();

                        // 拿到字节数组，想干啥就干啥
                        Blog.BlogContent = Encoding.UTF8.GetString(data);
                    }
                    catch 
                    {
                        
                    }

                    #region 公共校验
                    if (string.IsNullOrWhiteSpace(Blog.BlogTitle))
                    {
                        MessageBox.Show("标题不能为空！", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    if (string.IsNullOrWhiteSpace(Blog.BlogContent))
                    {
                        MessageBox.Show("内容不能为空！", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    #endregion

                    if (editId > 0)
                    {
                        var exp = Expressionable.Create<ViewBlog>();
                        exp.And(b => b.BlogTitle == Blog.BlogTitle);
                        exp.And(b => b.BlogId != Blog.BlogId);

                        var list = service.GetList(exp);
                        if (list.Count != 0)
                        {
                            MessageBox.Show("博客标题和其他博客重复！", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }

                        if (!service.Update(Blog))
                        {
                            MessageBox.Show("保存失败！请联系管理员！", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }
                    }
                    else
                    {
                        var exp = Expressionable.Create<ViewBlog>();
                        exp.And(b => b.BlogTitle == Blog.BlogTitle);
                        var list = service.GetList(exp);
                        if (list.Count != 0)
                        {
                            MessageBox.Show("博客标题已存在！", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }

                        if (!service.Add(Blog))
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

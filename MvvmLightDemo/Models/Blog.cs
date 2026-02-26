using GalaSoft.MvvmLight;
using SqlSugar;
using System;

namespace MvvmLightDemo.Models
{
    [SugarTable("Blog")]
    public class Blog : ObservableObject
    {
        private int blogId;
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public int BlogId
        {
            get { return blogId; }
            set { blogId = value; RaisePropertyChanged(); }
        }

        private string blogTitle;
        public string BlogTitle
        {
            get { return blogTitle; }
            set { blogTitle = value; RaisePropertyChanged(); }
        }

        private string blogContent;
        public string BlogContent
        {
            get { return blogContent; }
            set { blogContent = value; RaisePropertyChanged(); }
        }

        private int createUserId;
        public int CreateUserId
        {
            get { return createUserId; }
            set { createUserId = value; RaisePropertyChanged(); }
        }

        private DateTime createTime;
        public DateTime CreateTime
        {
            get { return createTime; }
            set { createTime = value; RaisePropertyChanged(); }
        }

    }
}

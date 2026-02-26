using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MvvmLightDemo.Models.DTO
{
    [SugarTable("v_Blog")]
    public class ViewBlog : Blog
    {
        private string createUserName;
        public string CreateUserName
        {
            get { return createUserName; }
            set { createUserName = value; RaisePropertyChanged(); }
        }
    }
}

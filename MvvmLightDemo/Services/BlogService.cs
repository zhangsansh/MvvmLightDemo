using MvvmLightDemo.Helpers;
using MvvmLightDemo.Models;
using MvvmLightDemo.Models.DTO;
using SqlSugar;
using System.Collections.Generic;

namespace MvvmLightDemo.Services
{
    public class BlogService : IService<Blog, ViewBlog>
    {
        public bool Add(Blog model)
        {
            return SqlSugarHelper.Db.Insertable(model).ExecuteCommand() > 0;
        }

        public bool Delete(int primaryKey)
        {
            return SqlSugarHelper.Db.Deleteable<Blog>().In(primaryKey).ExecuteCommand() > 0;
        }

        public List<ViewBlog> GetList(Expressionable<ViewBlog> exp)
        {
            return SqlSugarHelper.Db.Queryable<ViewBlog>().Where(exp.ToExpression()).ToList();
        }

        public List<ViewBlog> GetListByPage(Expressionable<ViewBlog> exp, int page, int pageSize, ref int totalCount)
        {
            return SqlSugarHelper.Db.Queryable<ViewBlog>().Where(exp.ToExpression()).OrderBy("BlogId desc").ToPageList(page, pageSize, ref totalCount);
        }

        public Blog GetModel(int primaryKey)
        {
            return SqlSugarHelper.Db.Queryable<Blog>().InSingle(primaryKey);
        }

        public bool Update(Blog model)
        {
            return SqlSugarHelper.Db.Updateable(model).ExecuteCommand() > 0;
        }
    }
}

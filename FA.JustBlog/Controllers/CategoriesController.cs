using FA.JustBlog.Core.Data;
using FA.JustBlog.Core.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace FA.JustBlog.Controllers
{
    public class CategoriesController : Controller
    {
        private CategoryRepository categoryRepository = new CategoryRepository();
        private JustBlogContext context = new JustBlogContext();

        // GET: Categories
        public ActionResult Index()
        {
            var category = categoryRepository.GetAll();
            return PartialView("Index", category);
        }

        [ChildActionOnly]
        public ActionResult Menu()
        {
            var category = categoryRepository.GetAll();
            return PartialView("Index", category);
        }
    }
}
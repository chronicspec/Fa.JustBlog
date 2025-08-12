using FA.JustBlog.Core.Data;
using FA.JustBlog.Core.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace FA.JustBlog.Controllers
{
    public class PostsController : Controller
    {
        private PostRepository postRepository = new PostRepository();
        private JustBlogContext db = new JustBlogContext();
        // GET: Posts
        public ActionResult Index()
        {
            var post = postRepository.GetAll();
            return View(post);
        }

        //GET: By Category Name
        public ActionResult ByCategoryName(string name)
        {
            var postByCategoryName = postRepository.GetPostsByCategory(name);
            return View(postByCategoryName);
        }

        // GET: Details
        public ActionResult Details(int year, int month, string title)
        {
            var post = postRepository.FindPost(year, month, title);
            if (post == null)
                return HttpNotFound();

            return View("Details", post);
        }

        // GET: Lastest Posts
        [ChildActionOnly]
        public ActionResult LastestPosts()
        {
            var post = postRepository.GetLatestPost(5);
            return PartialView("_ListLastestPosts", post);
        }

        //GET: Highest Posts
        public ActionResult HighestPost()
        {
            var post = postRepository.GetHighestPosts(5);
            return View(post);
        }

        //GET:  Most Viewed Posts
        [ChildActionOnly]
        public ActionResult MostViewedPosts()
        {
            var post = postRepository.GetMorstViewedPosts(5);
            return PartialView("_ListMostViewedPosts", post);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FA.JustBlog.Core.Models;

namespace FA.JustBlog.Core.Repository
{
    public class PostRepository : Repository<Post>, IPostRepository
    {
        public int CountPostsForCategory(string category)
        {
            return Context.Posts.Count(p => p.Category.Name == category);
        }

        public int CountPostsForTag(string tag)
        {
            return Context.Posts.Count(t => t.Tags.Any(x => x.Name == tag));
        }

        public Post FindPost(int year, int month, string urlSlug)
        {
            return Context.Posts.FirstOrDefault(p => p.Modified.Year == year && p.Modified.Month ==
                month && p.UrlSlug == urlSlug && p.Published == true);
        }

        public IList<Post> GetLatestPost(int size)
        {
            return Context.Posts.Where(p => p.Published == true)
                .OrderByDescending(p => p.PostedOn).Take(size).ToList();
        }

        public IList<Post> GetPostsByCategory(string category)
        {
            return Context.Posts.Where(p => p.Published == true && p.Category.Name == category).ToList();
        }
        public IList<Post> GetPostsByCategory(int categoryId)
        {
            return Context.Posts.Where(p => p.CategoryId == categoryId).ToList();
        }

        public IList<Post> GetPostsByMonth(DateTime monthYear)
        {
            return Context.Posts.Where(p => p.PostedOn.Month == monthYear.Month && p.PostedOn.Year == monthYear.Year).ToList();
        }

        public IList<Post> GetPostsByTag(string tag)
        {

            return Context.Posts.Where(x => x.Tags.Any(t => t.Name == tag)).ToList();
        }

        public IList<Post> GetPublishedPosts()
        {
            return Context.Posts.Where(p => p.Published == true).ToList();
        }

        public IList<Post> GetUnpublishedPosts()
        {
            return Context.Posts.Where(p => p.Published == false).ToList();
        }

        public IList<Post> GetMorstViewedPosts(int size)
        {
            return Context.Posts.OrderByDescending(p => p.ViewCount).Take(size).ToList();
        }

        public IList<Post> GetHighestPosts(int size)
        {
            return Context.Posts.OrderByDescending(p => p.Rate).Take(size).ToList();
        }
    }

}

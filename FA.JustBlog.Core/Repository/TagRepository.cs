using FA.JustBlog.Core.Models;
using System.Linq;

namespace FA.JustBlog.Core.Repository
{
    public class TagRepository : Repository<Tag>, ITagRepository
    {
        public Tag GetTagByUrlSlug(string urlSlug)
        {
            return Context.Tags.FirstOrDefault(t => t.UrlSlug == urlSlug);
        }
    }
}

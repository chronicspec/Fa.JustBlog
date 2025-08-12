using FA.JustBlog.Core.Models;

namespace FA.JustBlog.Core.Repository
{
    public interface ITagRepository : IRepository<Tag>
    {
        Tag GetTagByUrlSlug(string urlSlug);
    }
}

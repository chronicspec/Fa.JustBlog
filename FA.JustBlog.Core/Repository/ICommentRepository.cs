using FA.JustBlog.Core.Models;
using System.Collections.Generic;

namespace FA.JustBlog.Core.Repository
{
    public interface ICommentRepository : IRepository<Comment>
    {
        int AddComment(int postId, string commentName, string commentEmail, string commentTitle,
            string commentBody);

        IEnumerable<Comment> GetCommentsForPost(int postId);

        IEnumerable<Comment> GetCommentsForPost(Post post);
    }
}
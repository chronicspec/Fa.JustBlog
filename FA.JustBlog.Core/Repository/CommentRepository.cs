using FA.JustBlog.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace FA.JustBlog.Core.Repository
{
    public class CommentRepository : Repository<Comment>, ICommentRepository
    {
        public int AddComment(int postId, string name, string email, string commentHeader, string commentText)
        {
            var comment = new Comment()
            {
                Name = name,
                Email = email,
                CommentHeader = commentHeader,
                CommentText = commentText,
                CommentTime = DateTime.Now,
                PostId = postId
            };
            Context.Comments.Add(comment);
            return Context.SaveChanges();
        }

        public IEnumerable<Comment> GetCommentsForPost(int postId)
        {
            return Context.Comments.Where(x => x.PostId == postId).ToList();
        }

        public IEnumerable<Comment> GetCommentsForPost(Post post)
        {
            return Context.Comments.Where(x => x.PostId == post.Id).ToList();
        }
    }
}
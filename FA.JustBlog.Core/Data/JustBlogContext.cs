using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FA.JustBlog.Core.Models;

namespace FA.JustBlog.Core.Data
{
    public class JustBlogContext : DbContext
    {
        public JustBlogContext() : base("JustBlogContext")
        {
            Database.SetInitializer(new JustBlogInitializer());
        }

        public DbSet<Category> Categories { get; set; }

        public DbSet<Post> Posts { get; set; }

        public DbSet<Tag> Tags { get; set; }

        public DbSet<Comment> Comments { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Post>()
                .HasMany<Tag>(s => s.Tags)
                .WithMany(c => c.Posts)
                .Map(cs =>
                {
                    cs.MapLeftKey("PostId");
                    cs.MapRightKey("TagId");
                    cs.ToTable("PostTagMap");
                });

            base.OnModelCreating(modelBuilder);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FA.JustBlog.Core.Models;

namespace FA.JustBlog.Core.Data
{
    public class JustBlogInitializer : DropCreateDatabaseIfModelChanges<JustBlogContext>
    {
        protected override void Seed(JustBlogContext context)
        {
            if (context.Categories.Any(x => x.Name == "Languages"))
            {
                return;
            }

            var categories = new List<Category>
            {
                new Category
                {
                    Name = "Languages",
                    UrlSlug ="languages",
                    Description = "This is languages category"
                },
                new Category
                {
                    Name = ".NET",
                    UrlSlug ="languages",
                    Description = "This is languages category"
                },
                new Category
                {
                    Name = ".NET Core",
                    UrlSlug ="languages",
                    Description = "This is languages category"
                },
                new Category
                {
                    Name = "Mobile",
                    UrlSlug ="mobile",
                    Description = "This is mobile category"
                },
                new Category
                {
                    Name = "ASP.NET Core",
                    UrlSlug ="aspnet-core",
                    Description = "This is ASP.NET Core category"
                },
            };
            context.Categories.AddRange(categories);

            var tags = new List<Tag>
            {
                new Tag
                {
                    Name = "C#",
                    UrlSlug = "c-sharp",
                    Description = "This is C# tag",
                    Count = 1
                },
                new Tag
                {
                    Name = ".NET",
                    UrlSlug = "net",
                    Description = "This is .NET tag",
                    Count = 2
                },
                new Tag
                {
                    Name = ".NET Core",
                    UrlSlug = "net-core",
                    Description = "This is .NET Core tag",
                    Count = 3
                },
                new Tag
                {
                    Name = ".NET 5.0",
                    UrlSlug = "net-5",
                    Description = "This is .NET Core tag",
                    Count = 3
                },
            };
            context.Tags.AddRange(tags);

            var posts = new List<Post>
            {
                new Post
                {
                    Title = "What’s new in Windows Forms runtime in .NET 5.0",
                    ShortDescription = "Since Windows Forms was open sourced in late 2018, and ported to .NET Core, both the team and our external contributors have been busy fixing old bugs and adding new features. In this post we are going to talk about what’s new in Windows Forms runtime in .NET 5.0.",
                    PostContent = "Since Windows Forms was open sourced in late 2018, and ported to .NET Core, both the team and our external contributors have been busy fixing old bugs and adding new features. In this post we are going to talk about what’s new in Windows Forms runtime in .NET 5.0.",
                    UrlSlug="whats-new-in-windows-forms-runtime-in-net-5-0",
                    Published = true,
                    PostedOn = DateTime.Now,
                    Modified = DateTime.Now,
                    Category = categories.FirstOrDefault(x=>x.Name==".NET Core"),
                    Tags = new List<Tag>
                    {
                        tags[0], tags[1]
                    },
                    ViewCount = 100,
                    RateCount = 50,
                    TotalRate = 50
                },
                new Post
                {
                    Title = ".NET December 2020 Updates – 5.0.1",
                    ShortDescription = "Today, we are releasing the .NET December 2020 Update. These updates contains reliability and other non-security improvements. See the individual release notes for details on updated packages. Also starting today, .NET Core updates will be delivered via Microsoft Update including Windows Server Update Services (WSUS) and the Microsoft Update Catalog. See our previous post on about .NET Core updates coming to Microsoft Update for more information about this.",
                    PostContent = "Today, we are releasing the .NET December 2020 Update. These updates contains reliability and other non-security improvements. See the individual release notes for details on updated packages. Also starting today, .NET Core updates will be delivered via Microsoft Update including Windows Server Update Services (WSUS) and the Microsoft Update Catalog. See our previous post on about .NET Core updates coming to Microsoft Update for more information about this.",
                    UrlSlug="net-december-2020",
                    Published = true,
                    PostedOn = DateTime.Now,
                    Modified = DateTime.Now,
                    Category = categories.FirstOrDefault(x=>x.Name==".NET Core"),
                    Tags = new List<Tag>
                    {
                        tags[0], tags[1], tags[3]
                    },
                    ViewCount = 200,
                    RateCount = 150,
                    TotalRate = 170
                },
                new Post
                {
                    Title = ".NET Core 2.1, 3.1, and .NET 5.0 updates are coming to Microsoft Update",
                    ShortDescription = "Starting in December 2020, we will be delivering .NET Core updates on Windows via Microsoft Update. We have received many requests for this, particularly from organizations that acquire and manage all of their Microsoft-related updates via Microsoft (or Windows) Update. This change will enable organizations to manage .NET Framework and .NET Core updates in the same way. If you don’t want to use Microsoft Update to update .NET on your machines, you don’t have to, and can continue using one of the existing options.",
                    PostContent = "Starting in December 2020, we will be delivering .NET Core updates on Windows via Microsoft Update. We have received many requests for this, particularly from organizations that acquire and manage all of their Microsoft-related updates via Microsoft (or Windows) Update. This change will enable organizations to manage .NET Framework and .NET Core updates in the same way. If you don’t want to use Microsoft Update to update .NET on your machines, you don’t have to, and can continue using one of the existing options.",
                    UrlSlug="net-core-updates-coming-to-microsoft-update",
                    Published = true,
                    PostedOn = DateTime.Now,
                    Modified = DateTime.Now,
                    Category = categories.FirstOrDefault(x=>x.Name==".NET Core"),
                    Tags = new List<Tag>
                    {
                        tags[0], tags[1], tags[3]
                    },
                    ViewCount = 300,
                    RateCount = 50,
                    TotalRate = 170
                },
                new Post
                {
                    Title = "ML.NET Model Builder November Updates",
                    ShortDescription = "ML.NET is an open-source, cross-platform machine learning framework for .NET developers. It enables integrating machine learning into your .NET apps without requiring you to leave the .NET ecosystem or even have a background in ML or data science. ML.NET provides tooling (Model Builder UI in Visual Studio and the cross platform ML.NET CLI) that automatically trains custom machine learning models for you based on your scenario and data.",
                    PostContent = "ML.NET is an open-source, cross-platform machine learning framework for .NET developers. It enables integrating machine learning into your .NET apps without requiring you to leave the .NET ecosystem or even have a background in ML or data science. ML.NET provides tooling (Model Builder UI in Visual Studio and the cross platform ML.NET CLI) that automatically trains custom machine learning models for you based on your scenario and data.",
                    UrlSlug="ml-net-model-builder-november-updates",
                    Published = true,
                    PostedOn = DateTime.Now,
                    Modified = DateTime.Now,
                    Category = categories.FirstOrDefault(x=>x.Name==".NET"),
                    Tags = new List<Tag>
                    {
                        tags[0], tags[1]
                    },
                    ViewCount = 1000,
                    RateCount = 250,
                    TotalRate = 370
                },
                new Post
                {
                    Title = "Announcing ASP.NET Core in .NET 5",
                    ShortDescription = ".NET 5 is now released! .NET 5 is the next version of .NET Core and the future of the .NET platform. With .NET 5 you have everything you need to build rich, interactive front end web UI and powerful backend services.",
                    PostContent = ".NET 5 is now released! .NET 5 is the next version of .NET Core and the future of the .NET platform. With .NET 5 you have everything you need to build rich, interactive front end web UI and powerful backend services.",
                    UrlSlug="announcing-asp-net-core-in-net-5",
                    Published = true,
                    PostedOn = DateTime.Now,
                    Modified = DateTime.Now,
                    Category = categories.FirstOrDefault(x=>x.Name=="ASP.NET Core"),
                    Tags = new List<Tag>
                    {
                        tags[0], tags[1], tags[3]
                    },
                    ViewCount = 2300,
                    RateCount = 1050,
                    TotalRate = 1700
                },
                new Post
                {
                    Title = "Unified Blazor UI in the Mobile Blazor Bindings Preview 5",
                    ShortDescription = "I’m excited to announce that today we are releasing the Mobile Blazor Bindings Preview 5 update that adds support for sharing UI between web apps and mobile/desktop apps.",
                    PostContent = "I’m excited to announce that today we are releasing the Mobile Blazor Bindings Preview 5 update that adds support for sharing UI between web apps and mobile/desktop apps.",
                    UrlSlug="unified-ui-mobile-blazor-bindings-preview-5",
                    Published = true,
                    PostedOn = DateTime.Now,
                    Modified = DateTime.Now,
                    Category = categories.FirstOrDefault(x=>x.Name=="ASP.NET Core"),
                    Tags = new List<Tag>
                    {
                        tags[0], tags[1], tags[3]
                    },
                    ViewCount = 2300,
                    RateCount = 1050,
                    TotalRate = 1700
                },
                new Post
                {
                    Title = "gRPC performance improvements in .NET 5",
                    ShortDescription = "gRPC is a modern open source remote procedure call framework. There are many exciting features in gRPC: real-time streaming, end-to-end code generation, and great cross-platform support to name a few. The most exciting to me, and consistently mentioned by developers who are interested in gRPC, is performance.",
                    PostContent = "gRPC is a modern open source remote procedure call framework. There are many exciting features in gRPC: real-time streaming, end-to-end code generation, and great cross-platform support to name a few. The most exciting to me, and consistently mentioned by developers who are interested in gRPC, is performance.",
                    UrlSlug="grpc-performance-improvements-in-net-5",
                    Published = true,
                    PostedOn = DateTime.Now,
                    Modified = DateTime.Now,
                    Category = categories.FirstOrDefault(x=>x.Name=="ASP.NET Core"),
                    Tags = new List<Tag>
                    {
                        tags[0], tags[1], tags[3]
                    },
                    ViewCount = 2300,
                    RateCount = 1050,
                    TotalRate = 1700
                },
            };
            context.Posts.AddRange(posts);

            context.SaveChanges();
        }
    }

}

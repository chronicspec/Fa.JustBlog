using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FA.JustBlog.Core.Models
{
    public class Post
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "The {0} is required")]
        [StringLength(255, ErrorMessage = "The {0} is between {1} and {2} characters", MinimumLength = 3)]
        public string Title { get; set; }

        [Display(Name = "Short Description")]
        [Required(ErrorMessage = "The {0} is required")]
        [MaxLength(1000, ErrorMessage = "The {0} cannot exceed {1} characters")]
        public string ShortDescription { get; set; }

        [Display(Name = "Post Content")]
        [Required(ErrorMessage = "The {0} is required")]
        public string PostContent { get; set; }

        [Required(ErrorMessage = "The {0} is required")]
        [StringLength(255, ErrorMessage = "The {0} is between {1} and {2} characters", MinimumLength = 3)]
        [Display(Name = "Url Slug")]
        public string UrlSlug { get; set; }

        public bool Published { get; set; }

        [Display(Name = "Posted On")]
        public DateTime PostedOn { get; set; }

        public DateTime Modified { get; set; }

        [ForeignKey("Category")]
        public int CategoryId { get; set; }

        public virtual Category Category { get; set; }

        public virtual ICollection<Tag> Tags { get; set; }

        public virtual ICollection<Comment> Comments { get; set; }

        [Display(Name = "View Count")]
        public int ViewCount { get; set; }

        [Display(Name = "Rate Count")]
        public int RateCount { get; set; }

        [Display(Name = "Total Rate")]
        public int TotalRate { get; set; }

        [NotMapped]
        public decimal Rate { 
            get => (decimal)TotalRate / RateCount; 
        }

    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FA.JustBlog.Core.Models
{
    public class Tag
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "The {0} is required")]
        [StringLength(255, ErrorMessage = "The {0} is between {1} and {2} characters", MinimumLength = 2)]
        public string Name { get; set; }

        [Display(Name = "Url Slug")]
        [Required(ErrorMessage = "The {0} is required")]
        [StringLength(255, ErrorMessage = "The {0} is between {1} and {2} characters", MinimumLength = 2)]
        public string UrlSlug { get; set; }

        [Required(ErrorMessage = "The {0} is required")]
        [MaxLength(255, ErrorMessage = "The {0} cannot exceed {1} characters")]
        public string Description { get; set; }

        public int Count { get; set; }

        public virtual ICollection<Post> Posts { get; set; }

    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FA.JustBlog.Core.Models
{
    public class Comment
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "The {0} is required")]
        [StringLength(255, ErrorMessage = "The {0} is between {1} and {2} characters", MinimumLength = 3)]
        public string Name { get; set; }

        [Required(ErrorMessage = "The {0} is required")]
        [StringLength(255, ErrorMessage = "The {0} is between {1} and {2} characters", MinimumLength = 3)]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }

        [Display(Name = "Comment Header")]
        [StringLength(255, ErrorMessage = "The {0} is between {1} and {2} characters", MinimumLength = 3)]
        public string CommentHeader { get; set; }

        [Display(Name = "Comment Text")]
        [StringLength(1000, ErrorMessage = "The {0} is between {1} and {2} characters", MinimumLength = 10)]
        public string CommentText { get; set; }

        [Display(Name = "Comment Time")]
        public DateTime CommentTime { get; set; }

        [ForeignKey("Post")]
        public int PostId { get; set; }

        public Post Post { get; set; }
    }
}

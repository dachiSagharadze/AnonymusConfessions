using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace api.Models
{
    public class Post
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string Content { get; set; } = null!;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string UserId { get; set; } = null!;
        public User User { get; set; } = null!;
        public int LikeCount { get; set; }
        public string AuthorUsername { get; set; } = null!;

        //Navigation
        public ICollection<Likes> Likes { get; set; } = new List<Likes>();
        public ICollection<Comments> Comments { get; set; } = null!;
    }
}
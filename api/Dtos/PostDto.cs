using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace api.Dtos
{
    public class PostDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string Content { get; set; } = null!;
        public int LikeCount { get; set; }
        public string UserId { get; set; } = null!;
        public string AuthorUsername { get; set; } = null!;
    }
}
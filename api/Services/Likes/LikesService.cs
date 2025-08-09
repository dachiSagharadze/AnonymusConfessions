using System;
using System.Linq;
using System.Threading.Tasks;
using api.Data;
using api.Dtos;
using Microsoft.EntityFrameworkCore;

namespace api.Services.Likes
{
    public class LikesService : ILikesService
    {
        private readonly AppDBContext _context;

        public LikesService(AppDBContext context)
        {
            _context = context;
        }

        public async Task<PostDto> LikeAsync(int postId, string userId)
        {
            var post = await _context.Posts
                .Include(p => p.Likes)
                .FirstOrDefaultAsync(p => p.Id == postId);

            if (post == null) throw new Exception("Post not found");

            var existingLike = post.Likes.FirstOrDefault(l => l.UserId == userId);

            if (existingLike != null) throw new Exception("You already liked this post");

            post.Likes.Add(new Models.Likes
            {
                PostId = postId,
                UserId = userId
            });
            post.LikeCount++;

            await _context.SaveChangesAsync();

            return new PostDto
            {
                Title = post.Title,
                Content = post.Content,
                LikeCount = post.LikeCount,
                UserId = post.UserId,
                AuthorUsername = post.AuthorUsername
            };
        }

        public async Task<PostDto> DislikeAsync(int postId, string userId)
        {
            var post = await _context.Posts
                .Include(p => p.Likes)
                .FirstOrDefaultAsync(p => p.Id == postId);

            if (post == null) throw new Exception("Post not found");

            var existingLike = post.Likes.FirstOrDefault(l => l.UserId == userId);

            if (existingLike == null) throw new Exception("You have not liked this post yet");

            _context.Likes.Remove(existingLike);
            post.LikeCount--;

            await _context.SaveChangesAsync();

            return new PostDto
            {
                Id = post.Id,
                Title = post.Title,
                Content = post.Content,
                LikeCount = post.LikeCount,
                UserId = post.UserId,
                AuthorUsername = post.AuthorUsername
            };
        }
    }
}

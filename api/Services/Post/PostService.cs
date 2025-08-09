using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Data;
using api.Dtos;
using api.Models;
using api.Services.Post;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace api.Services
{
    public class PostService : IPostService
    {
        private readonly AppDBContext _context;
        public PostService(AppDBContext context)
        {
            _context = context;
        }
        public async Task<PostDto?> CreateAsync(CreatePostDto createPostDto, string userId)
        {
            var userWithId = await _context.Users.FindAsync(userId);
            if (userWithId == null)
                throw new ArgumentException($"User with ID '{userId}' not found.");

            var username = userWithId.UserName;
            if (username == null) throw new Exception("Username with that id has no username");

            var post = new api.Models.Post
            {
                Title = createPostDto.Title,
                Content = createPostDto.Content,
                UserId = userId,
                AuthorUsername = username
            };

            await _context.AddAsync(post);
            await _context.SaveChangesAsync();

            await _context.Entry(post).Reference(p => p.User).LoadAsync();

            var authorName = post.User.UserName;
            if (authorName == null) return null;

            return new PostDto
            {
                Id = post.Id,
                Title = post.Title,
                Content = post.Content,
                LikeCount = post.Likes.Count,
                UserId = post.UserId,
                AuthorUsername = authorName
            };
        }

        public async Task<PostDto?> Delete(int id, string userId)
        {
            var post = await _context.Posts.FirstOrDefaultAsync(p => p.Id == id);

            if (post == null) return null;

             if (post.UserId != userId)
                throw new UnauthorizedAccessException("You are not allowed to delete other users' posts.");


            _context.Posts.Remove(post);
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

        public async Task<IEnumerable<PostDto?>> GetAllAsync()
        {

            var posts = await _context.Posts
            .Include(p => p.User)
            .Include(p => p.Likes)
            .ToListAsync();

            return posts.Select(p => new PostDto
            {
                Id = p.Id,
                Title = p.Title,
                Content = p.Content,
                LikeCount = p.Likes.Count,
                UserId = p.UserId,
                AuthorUsername = p.User?.UserName
            });
        }
        

        public async Task<PostDto?> GetByIdAsync(int id)
        {
            var postModel = await _context.Posts.Include(p => p.User).Include(p => p.Likes).FirstOrDefaultAsync(p => p.Id == id);
            
            if (postModel == null) return null;

            var postDto = new PostDto
            {
                Id = postModel.Id,
                Title = postModel.Title,
                Content = postModel.Content,
                LikeCount = postModel.Likes.Count,
                UserId = postModel.UserId,
                AuthorUsername = postModel.User.UserName
            };

            return postDto;
        }

        public async Task<PostDto?> UpdateAsync(int postId, CreatePostDto createPostDto, string userId)
        {
            var post = await _context.Posts.Include(p => p.User).Include(p => p.Likes).FirstOrDefaultAsync(p => p.Id == postId);
            if (post == null) return null;

            if (post.UserId != userId) return null;

            post.Content = createPostDto.Content;
            post.Title = createPostDto.Title;

            await _context.SaveChangesAsync();

            return new PostDto
            {
                Id = post.Id,
                Title = post.Title,
                Content = post.Content,
                LikeCount = post.Likes.Count,
                UserId = post.UserId,
                AuthorUsername = post.User.UserName
            };
        }
    }
}
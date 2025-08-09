using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using api.Dtos;

namespace api.Services.Post
{
    public interface IPostService
    {
        Task<IEnumerable<PostDto?>> GetAllAsync();
        Task<PostDto?> GetByIdAsync(int id);
        Task<PostDto?> CreateAsync(CreatePostDto createPostDto, string userId);
        Task<PostDto?> Delete(int id, string userId);
        Task<PostDto?> UpdateAsync(int postId, CreatePostDto createPostDto, string userId);
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Dtos;

namespace api.Services.Likes
{
    public interface ILikesService
    {
        Task<PostDto> LikeAsync(int postId, string userId);
        Task<PostDto> DislikeAsync(int postId, string userId);
    }
}
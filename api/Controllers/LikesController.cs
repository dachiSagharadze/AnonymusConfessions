using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using api.Services.Likes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers
{
    [Authorize]
    [Route("api/Likes")]
    [ApiController]
    public class LikesController : ControllerBase
    {
        private readonly ILikesService _likesService;
        public LikesController(ILikesService likesService)
        {
            _likesService = likesService;
        }
        [HttpPost("{postId}/Like")]
        public async Task<IActionResult> LikeAsync([FromRoute] int postId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
                return Unauthorized("User ID not found in token");

            var post = await _likesService.LikeAsync(postId, userId);

            if (post == null)
                return NotFound("Post not found");

            return Ok(post);
        }
        [HttpPost("{postId}/Dislike")]
        public async Task<IActionResult> DislikeAsync([FromRoute] int postId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
                return Unauthorized("User ID not found in token");

            var post = await _likesService.DislikeAsync(postId, userId);

            if (post == null)
                return NotFound("Post not found");

            return Ok(post);
        }
    }
}
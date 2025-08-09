using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using api.Dtos;
using api.Services.Post;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers
{
    [Authorize]
    [Route("api/Post")]
    [ApiController]
    public class PostController : ControllerBase
    {
        private readonly IPostService _postService;
        public PostController(IPostService postService)
        {
            _postService = postService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var posts = await _postService.GetAllAsync();
            return Ok(posts);
        }
        [HttpGet("{Id}")]
        public async Task<IActionResult> GetById([FromRoute] int Id)
        {
            var post = await _postService.GetByIdAsync(Id);

            if (post == null) return BadRequest("Post with that id not found!");

            return Ok(post);
        }
        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody] CreatePostDto createPostDto)
        {
            try
            {
                var userId = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
                if (userId == null)
                    return Unauthorized();
                
                var postDto = await _postService.CreateAsync(createPostDto, userId);
                return CreatedAtAction(nameof(GetById), new { id = postDto.Id }, postDto);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null) return Unauthorized("User with that id not fonund");

            try
            {
                var post = await _postService.Delete(id, userId);
                if (post == null) return BadRequest("Post with that id not found!");

                return Ok(post);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
        }

        [HttpPut("{postId}")]
        public async Task<IActionResult> Update([FromRoute] int postId, [FromBody] CreatePostDto createPostDto)
        {
            var userId = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
            if (userId == null)
                return Unauthorized();

            var post = await _postService.UpdateAsync(postId, createPostDto, userId);

            if (post == null) return BadRequest("Post with that id not found!");

            return Ok(post);
        }
    }
}
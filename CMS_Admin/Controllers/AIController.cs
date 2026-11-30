using System;
using System.Security.Claims;
using System.Threading.Tasks;
using CMS_Admin.BAL.Helpers;
using CMS_Admin.BAL.Services;
using CMS_Admin.Models;
using CMS_Admin.Models.AI;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CMS_Admin.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AIController : ControllerBase
    {
        private readonly IAIService _aiService;
        private readonly IFileLoggerService _logger;

        public AIController(IAIService aiService, IFileLoggerService logger)
        {
            _aiService = aiService;
            _logger = logger;
        }

        [HttpGet("status")]
        [AllowAnonymous]
        public async Task<IActionResult> GetStatus()
        {
            try
            {
                var status = await _aiService.GetStatusAsync();
                return Ok(new ApiResponse<AIStatusDto>
                {
                    Success = true,
                    Message = "AI status retrieved successfully.",
                    Data = status,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in AIController.GetStatus", ex, nameof(AIController));
                return Ok(new ApiResponse<AIStatusDto>
                {
                    Success = true,
                    Message = "Could not check AI provider status.",
                    Data = new AIStatusDto
                    {
                        IsEnableAI = _aiService.IsAIEnabled(),
                        Provider = "Ollama",
                        Model = _aiService.GetModelName(),
                        IsAvailable = false
                    },
                    StatusCode = 200
                });
            }
        }

        [HttpPost("chat")]
        [AllowAnonymous]
        public async Task<IActionResult> Chat([FromBody] AIChatRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Message))
            {
                return BadRequest(new ApiResponse<string>
                {
                    Success = false,
                    Message = "Message cannot be empty.",
                    StatusCode = 400
                });
            }

            if (request.Message.Length > 4000)
            {
                return BadRequest(new ApiResponse<string>
                {
                    Success = false,
                    Message = "Message cannot exceed 4000 characters.",
                    StatusCode = 400
                });
            }

            if (!_aiService.IsAIEnabled())
            {
                return Ok(new ApiResponse<AIChatResponse>
                {
                    Success = false,
                    Message = "AI chatbot is currently disabled in system settings.",
                    Data = new AIChatResponse
                    {
                        Success = false,
                        Answer = "The AI Assistant is currently disabled in the configuration.",
                        ErrorMessage = "AI is disabled."
                    },
                    StatusCode = 200
                });
            }

            try
            {
                long userId = 0;
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (!string.IsNullOrEmpty(userIdClaim))
                {
                    long.TryParse(userIdClaim, out userId);
                }

                var response = await _aiService.ChatAsync(request, userId);

                return Ok(new ApiResponse<AIChatResponse>
                {
                    Success = response.Success,
                    Message = response.Success ? "Response generated successfully." : (response.ErrorMessage ?? "Failed to get AI response."),
                    Data = response,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in AIController.Chat", ex, nameof(AIController));
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "An internal server error occurred while processing the chat request: " + ex.Message,
                    StatusCode = 500
                });
            }
        }

        [HttpPost("generate-content")]
        [Authorize]
        public async Task<IActionResult> GenerateContent([FromBody] AIContentGenerateRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Module) || request.Fields == null || request.Fields.Count == 0)
            {
                return BadRequest(new ApiResponse<AIContentGenerateResponse>
                {
                    Success = false,
                    Message = "Module and at least one input field are required for AI content generation.",
                    StatusCode = 400
                });
            }

            if (!_aiService.IsContentGenerationEnabled())
            {
                return BadRequest(new ApiResponse<AIContentGenerateResponse>
                {
                    Success = false,
                    Message = "AI content generation is currently disabled in system settings.",
                    StatusCode = 400
                });
            }

            try
            {
                long userId = 0;
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (!string.IsNullOrEmpty(userIdClaim))
                {
                    long.TryParse(userIdClaim, out userId);
                }

                var response = await _aiService.GenerateContentAsync(request, userId);

                if (response == null || !response.Success)
                {
                    return StatusCode(500, new ApiResponse<AIContentGenerateResponse>
                    {
                        Success = false,
                        Message = response?.Message ?? "Unable to generate content from AI service.",
                        Data = response,
                        StatusCode = 500
                    });
                }

                return Ok(new ApiResponse<AIContentGenerateResponse>
                {
                    Success = true,
                    Message = response.Message ?? "Content generated successfully.",
                    Data = response,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in AIController.GenerateContent", ex, nameof(AIController));
                return StatusCode(500, new ApiResponse<AIContentGenerateResponse>
                {
                    Success = false,
                    Message = "Unable to generate content: " + ex.Message,
                    StatusCode = 500
                });
            }
        }

        [HttpPost("generate-news")]
        [Authorize]
        public async Task<IActionResult> GenerateNews([FromBody] AINewsGenerateRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Title))
            {
                return BadRequest(new ApiResponse<AINewsGenerateResponse>
                {
                    Success = false,
                    Message = "Title is required for news generation.",
                    StatusCode = 400
                });
            }

            if (!_aiService.IsContentGenerationEnabled())
            {
                return BadRequest(new ApiResponse<AINewsGenerateResponse>
                {
                    Success = false,
                    Message = "AI content generation is currently disabled in system settings.",
                    StatusCode = 400
                });
            }

            try
            {
                long userId = 0;
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (!string.IsNullOrEmpty(userIdClaim))
                {
                    long.TryParse(userIdClaim, out userId);
                }

                var generatedContent = await _aiService.GenerateNewsAsync(request, userId);

                if (generatedContent == null)
                {
                    return StatusCode(500, new ApiResponse<AINewsGenerateResponse>
                    {
                        Success = false,
                        Message = "Unable to generate news content.",
                        StatusCode = 500
                    });
                }

                return Ok(new ApiResponse<AINewsGenerateResponse>
                {
                    Success = true,
                    Message = "News content generated successfully.",
                    Data = generatedContent,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in AIController.GenerateNews", ex, nameof(AIController));
                return StatusCode(500, new ApiResponse<AINewsGenerateResponse>
                {
                    Success = false,
                    Message = "Unable to generate news content.",
                    StatusCode = 500
                });
            }
        }
    }
}

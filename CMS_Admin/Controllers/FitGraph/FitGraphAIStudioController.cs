using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CMS_Admin.BAL.Helpers;
using CMS_Admin.BAL.Services.FitGraph;
using CMS_Admin.Models;
using CMS_Admin.Models.FitGraph;

namespace CMS_Admin.Controllers.FitGraph
{
    [ApiController]
    [Route("api/fitgraph/ai-studio")]
    [AllowAnonymous]
    public class FitGraphAIStudioController : ControllerBase
    {
        private readonly IFitGraphAIService _aiService;
        private readonly IFileLoggerService _logger;

        public FitGraphAIStudioController(IFitGraphAIService aiService, IFileLoggerService logger)
        {
            _aiService = aiService;
            _logger = logger;
        }

        [HttpPost("chat")]
        public async Task<IActionResult> Chat([FromBody] AIStudioChatRequest request, CancellationToken ct)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Message))
            {
                return BadRequest(new ApiResponse<string> { Success = false, Message = "Message is required.", StatusCode = 400 });
            }

            try
            {
                var customerId = GetCustomerId();
                var sessionKey = string.IsNullOrWhiteSpace(request.SessionKey) ? "guest-session" : request.SessionKey.Trim();
                var result = await _aiService.ChatAsync(request, customerId, sessionKey, ct);

                return Ok(new ApiResponse<AIStudioChatResponse>
                {
                    Success = true,
                    Message = "AI response generated from live catalogue.",
                    Data = result,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in FitGraphAIStudioController.Chat", ex, nameof(FitGraphAIStudioController));
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "Unable to process AI shopping request right now.",
                    StatusCode = 500
                });
            }
        }

        [HttpGet("conversations")]
        public IActionResult GetConversations([FromQuery] string? sessionKey)
        {
            try
            {
                var list = _aiService.GetConversations(GetCustomerId(), sessionKey);
                return Ok(new ApiResponse<List<AIConversationSummaryDto>>
                {
                    Success = true,
                    Message = "Conversations retrieved.",
                    Data = list,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in FitGraphAIStudioController.GetConversations", ex, nameof(FitGraphAIStudioController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to load conversations.", StatusCode = 500 });
            }
        }

        [HttpGet("conversations/{id:long}/messages")]
        public IActionResult GetMessages(long id, [FromQuery] string? sessionKey)
        {
            try
            {
                var list = _aiService.GetMessages(id, GetCustomerId(), sessionKey);
                return Ok(new ApiResponse<List<AIMessageDto>>
                {
                    Success = true,
                    Message = "Messages retrieved.",
                    Data = list,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception in FitGraphAIStudioController.GetMessages ({id})", ex, nameof(FitGraphAIStudioController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to load messages.", StatusCode = 500 });
            }
        }

        [HttpDelete("conversations/{id:long}")]
        public IActionResult DeleteConversation(long id, [FromQuery] string? sessionKey)
        {
            try
            {
                _aiService.DeleteConversation(id, GetCustomerId(), sessionKey);
                return Ok(new ApiResponse<string> { Success = true, Message = "Conversation cleared.", StatusCode = 200 });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception in FitGraphAIStudioController.DeleteConversation ({id})", ex, nameof(FitGraphAIStudioController));
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to delete conversation.", StatusCode = 500 });
            }
        }

        private long? GetCustomerId()
        {
            var userType = User.FindFirst("UserType")?.Value;
            var idClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userType == "Customer" && long.TryParse(idClaim, out var cid))
            {
                return cid;
            }
            return null;
        }
    }
}

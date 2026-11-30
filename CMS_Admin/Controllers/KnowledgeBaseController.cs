using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CMS_Admin.BAL.Helpers;
using CMS_Admin.BAL.Services;
using CMS_Admin.Models;

namespace CMS_Admin.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class KnowledgeBaseController : ControllerBase
    {
        private readonly IKnowledgeBaseService _knowledgeBaseService;
        private readonly IFileLoggerService _logger;

        public KnowledgeBaseController(IKnowledgeBaseService knowledgeBaseService, IFileLoggerService logger)
        {
            _knowledgeBaseService = knowledgeBaseService ?? throw new ArgumentNullException(nameof(knowledgeBaseService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Retrieves all active knowledge documents.
        /// </summary>
        [HttpGet("Documents")]
        public IActionResult GetAllDocuments([FromQuery] string? search)
        {
            try
            {
                var list = _knowledgeBaseService.GetAllDocuments(search);
                return Ok(new ApiResponse<List<KnowledgeDocumentListItemDto>>
                {
                    Success = true,
                    Message = "Knowledge documents retrieved successfully.",
                    Data = list,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in KnowledgeBaseController.GetAllDocuments", ex, nameof(KnowledgeBaseController));
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "Failed to load knowledge documents.",
                    StatusCode = 500
                });
            }
        }

        /// <summary>
        /// Retrieves a specific knowledge document and its chunks by ID.
        /// </summary>
        [HttpGet("Documents/{id:guid}")]
        public IActionResult GetDocumentById(Guid id)
        {
            try
            {
                var doc = _knowledgeBaseService.GetDocumentById(id);
                if (doc == null)
                {
                    return NotFound(new ApiResponse<string>
                    {
                        Success = false,
                        Message = "Knowledge document not found.",
                        StatusCode = 404
                    });
                }

                return Ok(new ApiResponse<KnowledgeDocumentDetailDto>
                {
                    Success = true,
                    Message = "Knowledge document retrieved successfully.",
                    Data = doc,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception in KnowledgeBaseController.GetDocumentById ({id})", ex, nameof(KnowledgeBaseController));
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "Failed to load knowledge document details.",
                    StatusCode = 500
                });
            }
        }

        /// <summary>
        /// Uploads, extracts text, chunks, and ingests a knowledge document.
        /// </summary>
        [HttpPost("Documents")]
        public async Task<IActionResult> UploadDocument([FromForm] IFormFile file, [FromForm] string? title)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest(new ApiResponse<string>
                {
                    Success = false,
                    Message = "Please select a valid document file to upload.",
                    StatusCode = 400
                });
            }

            try
            {
                var username = User.FindFirst(ClaimTypes.Name)?.Value 
                               ?? User.FindFirst("Username")?.Value 
                               ?? "ADMIN";

                var result = await _knowledgeBaseService.IngestDocumentAsync(file, title ?? string.Empty, username);

                if (!result.Success)
                {
                    return BadRequest(new ApiResponse<string>
                    {
                        Success = false,
                        Message = result.Message,
                        StatusCode = 400
                    });
                }

                return Ok(new ApiResponse<KnowledgeDocumentResponse>
                {
                    Success = true,
                    Message = result.Message,
                    Data = result.Document,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in KnowledgeBaseController.UploadDocument", ex, nameof(KnowledgeBaseController));
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "An error occurred while uploading and processing the document: " + ex.Message,
                    StatusCode = 500
                });
            }
        }

        /// <summary>
        /// Soft deletes a knowledge document.
        /// </summary>
        [HttpDelete("Documents/{id:guid}")]
        public IActionResult DeleteDocument(Guid id)
        {
            try
            {
                var username = User.FindFirst(ClaimTypes.Name)?.Value 
                               ?? User.FindFirst("Username")?.Value 
                               ?? "ADMIN";

                var result = _knowledgeBaseService.DeleteDocument(id, username);

                if (!result.Success)
                {
                    return NotFound(new ApiResponse<string>
                    {
                        Success = false,
                        Message = result.Message,
                        StatusCode = 404
                    });
                }

                return Ok(new ApiResponse<string>
                {
                    Success = true,
                    Message = result.Message,
                    Data = id.ToString(),
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception in KnowledgeBaseController.DeleteDocument ({id})", ex, nameof(KnowledgeBaseController));
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "Failed to delete knowledge document.",
                    StatusCode = 500
                });
            }
        }

        /// <summary>
        /// Generates missing vector embeddings for chunks (optionally filtered by Document ID).
        /// </summary>
        [HttpPost("Documents/GenerateEmbeddings")]
        public async Task<IActionResult> GenerateEmbeddings([FromQuery] Guid? documentId)
        {
            try
            {
                var result = await _knowledgeBaseService.GeneratePendingEmbeddingsAsync(documentId);
                return Ok(new ApiResponse<GenerateEmbeddingsResultDto>
                {
                    Success = true,
                    Message = result.Message,
                    Data = result,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception in KnowledgeBaseController.GenerateEmbeddings", ex, nameof(KnowledgeBaseController));
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "An error occurred while generating embeddings: " + ex.Message,
                    StatusCode = 500
                });
            }
        }
    }
}

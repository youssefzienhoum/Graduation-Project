using Localization.ServiceAbstraction.Translation;
using Localization.Shared.Dtos.Translation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Localization.Presentation_Api.Controllers
{

    [ApiController]
    //[Authorize(Roles = "Admin")]
    [Route("api/v1/admin/translations")]
    public class AdminTranslationsController( ITranslationService translationService) : ControllerBase
    {
        // GET: api/v1/admin/translations/keys
        [HttpGet("keys")]
        public async Task<ActionResult<IReadOnlyList<TranslationKeyAdminDto>>> GetKeys(
            [FromQuery] string? search,
            [FromQuery] string? @namespace,
            CancellationToken cancellationToken)
        {
            var keys = await translationService.GetKeysAsync(
                search,
                @namespace,
                cancellationToken);

            return Ok(keys);
        }

        // GET: api/v1/admin/translations/keys/{id}
        [HttpGet("keys/{id:guid}")]
        public async Task<ActionResult<TranslationKeyDetailsDto>> GetKeyById(
            Guid id,
            CancellationToken cancellationToken)
        {
            var key = await translationService.GetKeyByIdAsync(
                id,
                cancellationToken);

            return Ok(key);
        }

        // POST: api/v1/admin/translations/keys
        [HttpPost("keys")]
        public async Task<ActionResult<TranslationKeyAdminDto>> CreateKey(
            [FromBody] TranslationKeyRequest request,
            CancellationToken cancellationToken)
        {
            var key = await translationService.CreateKeyAsync(
                request,
                cancellationToken);

            return CreatedAtAction(
                nameof(GetKeyById),
                new { id = key.Id },
                key);
        }

        // PUT: api/v1/admin/translations/keys/{id}
        [HttpPut("keys/{id:guid}")]
        public async Task<ActionResult<TranslationKeyAdminDto>> UpdateKey(
            Guid id,
            [FromBody] TranslationKeyRequest request,
            CancellationToken cancellationToken)
        {
            var key = await translationService.UpdateKeyAsync(
                id,
                request,
                cancellationToken);

            return Ok(key);
        }

        // DELETE: api/v1/admin/translations/keys/{id}
        [HttpDelete("keys/{id:guid}")]
        public async Task<IActionResult> DeleteKey(
            Guid id,
            CancellationToken cancellationToken)
        {
            await translationService.DeleteKeyAsync(
                id,
                cancellationToken);

            return NoContent();
        }

        // PUT: api/v1/admin/translations/keys/{keyId}/languages/{languageId}
        [HttpPut("keys/{keyId:guid}/languages/{languageId:guid}")]
        public async Task<ActionResult<TranslationValueDto>> UpdateTranslation(
            Guid keyId,
            Guid languageId,
            [FromBody] UpdateTranslationRequest request,
            CancellationToken cancellationToken)
        {
            var translation = await translationService.UpdateTranslationAsync(
                keyId,
                languageId,
                request,
                cancellationToken);

            return Ok(translation);
        }

        // GET: api/v1/admin/translations/coverage
        [HttpGet("coverage")]
        public async Task<ActionResult<IReadOnlyList<TranslationCoverageDto>>> GetCoverage(
            CancellationToken cancellationToken)
        {
            var coverage = await translationService.GetCoverageAsync(
                cancellationToken);

            return Ok(coverage);
        }

        // GET: api/v1/admin/translations/missing/{languageId}
        [HttpGet("missing/{languageId:guid}")]
        public async Task<ActionResult<MissingTranslationsResponseDto>> GetMissingTranslations(
            Guid languageId,
            [FromQuery] string? @namespace,
            CancellationToken cancellationToken)
        {
            var missing = await translationService.GetMissingTranslationsAsync(
                languageId,
                @namespace,
                cancellationToken);

            return Ok(missing);
        }
    
}

}

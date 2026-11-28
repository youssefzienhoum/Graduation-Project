using Localization.ServiceAbstraction.Translation;
using Localization.Shared.Dtos.Translation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Localization.Presentation_Api.Controllers
{
    [ApiController]
    [Route("api/v1/translations")]
    public class TranslationController(ITranslationService translationService) : ControllerBase
    {

        [HttpGet("{languageId:guid}/{namespace}")]
        [ProducesResponseType(  typeof(TranslationResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TranslationResponseDto>>GetTranslations([FromQuery] Guid languageId,[FromQuery] string @namespace, CancellationToken cancellationToken)
        {
            var translations = await translationService.GetTranslationsAsync(languageId,  @namespace,  cancellationToken);

            return Ok(translations);
        }
    }
}


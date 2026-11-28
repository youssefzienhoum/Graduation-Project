using Localization.Shared.Dtos.Translation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Localization.ServiceAbstraction.Translation
{
    public  interface ITranslationService
    {
        //public 
        Task <TranslationResponseDto> GetTranslationsAsync(Guid languangeid, string @namespace =null!, CancellationToken cancellationToken = default);
        //admin
        Task<IReadOnlyList<TranslationKeyAdminDto>> GetKeysAsync( string? search = null, string? @namespace = null, CancellationToken cancellationToken = default);

        Task<TranslationKeyDetailsDto> GetKeyByIdAsync( Guid id, CancellationToken cancellationToken = default);

        Task<TranslationKeyAdminDto> CreateKeyAsync(TranslationKeyRequest request,  CancellationToken cancellationToken = default);

        Task<TranslationKeyAdminDto> UpdateKeyAsync( Guid id, TranslationKeyRequest request,  CancellationToken cancellationToken = default);

        Task DeleteKeyAsync( Guid id, CancellationToken cancellationToken = default);

        Task<TranslationValueDto> UpdateTranslationAsync(  Guid keyId,  Guid languageid, UpdateTranslationRequest request,  CancellationToken cancellationToken = default);

        Task<IReadOnlyList<TranslationCoverageDto>> GetCoverageAsync(CancellationToken cancellationToken = default);

        Task<MissingTranslationsResponseDto> GetMissingTranslationsAsync(Guid languageid,  string? @namespace = null,  CancellationToken cancellationToken = default);
    }
}

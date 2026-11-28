using AutoMapper;
using Localization.Domain.Contract;
using Localization.Domain.Entities;
using Localization.Service.Specifications;
using Localization.Service.Specifications.LanguageSpecification;
using Localization.Service.Specifications.Translation;
using Localization.ServiceAbstraction.Translation;
using Localization.Shared.Dtos.Translation;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Localization.Service.Services.Translation
{
    public class TranslationService(IUnitOfWork unitOfWork,IMapper mapper, ITranslationCache _cache) : ITranslationService
    {
        public async Task<TranslationKeyAdminDto> CreateKeyAsync(TranslationKeyRequest request, CancellationToken cancellationToken = default)
        {
            var keyName = request.Key?.Trim();
            var namespaceName = request.Namespace?.Trim();

            ValidateKeyRequest(request);

            var keyrepo = unitOfWork.GetRepository<TranslationKey, Guid>();
            var existingKey = await keyrepo.GetByIdAsync( new TranslationKeyByNameSpecification(  keyName,  namespaceName), cancellationToken);

            if (existingKey is not null)
                throw new InvalidOperationException(
                    $"Translation key '{namespaceName}.{keyName}' already exists.");

            var key = new TranslationKey
            {
                Id = Guid.NewGuid(),
                Key = keyName,
                Namespace = namespaceName,
                Description = request.Description?.Trim(),
                CreatedAt = DateTime.UtcNow
            };

            keyrepo.Add(key);

            await unitOfWork.SaveChangesAsync(cancellationToken);

            return mapper.Map<TranslationKeyAdminDto>(key);
        }

        public async Task DeleteKeyAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var keyrepo = unitOfWork.GetRepository<TranslationKey, Guid>();
            var key = await keyrepo. GetByIdAsync(
                new TranslationKeyByIdSpecification(id),
                cancellationToken);

            if (key is null)
                throw new KeyNotFoundException(
                    $"Translation key '{id}' was not found.");

            keyrepo.Remove(key);

            await unitOfWork.SaveChangesAsync(cancellationToken);
        }

        public async Task<TranslationKeyDetailsDto> GetKeyByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {

            var keyRepo =
         unitOfWork.GetRepository<TranslationKey, Guid>();

            var key = await keyRepo.GetByIdAsync(
                new TranslationKeyByIdSpecification(id),
                cancellationToken);

            if (key is null)
                throw new KeyNotFoundException(
                    $"Translation key '{id}' was not found.");

            return mapper.Map<TranslationKeyDetailsDto>(key);
        }

        public async Task<IReadOnlyList<TranslationKeyAdminDto>> GetKeysAsync(string? search = null, string? @namespace = null, CancellationToken cancellationToken = default)
        {
            var keys = await unitOfWork.GetRepository<TranslationKey,Guid>().GetAllAsync( new TranslationKeysAdminSpecification(search, @namespace), cancellationToken);

            return mapper.Map<IReadOnlyList<TranslationKeyAdminDto>>(keys);
        }

        public async Task<TranslationResponseDto> GetTranslationsAsync( Guid languageId, string @namespace,CancellationToken cancellationToken = default)
        {
            var cacheKey =
      $"translations:{languageId}";

            // Check Redis
            var cached = await _cache.GetAsync<TranslationResponseDto>(
                cacheKey,
                cancellationToken);

            if (cached is not null)
                return cached;
            var languageRepo = unitOfWork.GetRepository<Language, Guid>();

            // Get language
            var language = await languageRepo.GetByIdAsync(new LanguageByCodeSpecification(languageId));

            if (language is null || !language.IsEnabled)
                throw new KeyNotFoundException("Language not found or disabled.");
                

            var keys = await unitOfWork.GetRepository<TranslationKey, Guid>().GetAllAsync(new TranslationKeysForBundleSpecification( @namespace, languageId));

            var response = mapper.Map<TranslationResponseDto>(language);

            response.Namespace = @namespace;

            response.Translations = keys
                .SelectMany(key => key.Translations.Select(translation =>
                    new
                    {
                        key.Key,
                        translation.Value
                    }))
                .ToDictionary(
                    x => x.Key,
                    x => x.Value);
            await _cache.SetAsync(
                cacheKey,
                response,
                TimeSpan.FromMinutes(300),
                cancellationToken);


            return response;
        }

        public async Task<TranslationKeyAdminDto> UpdateKeyAsync( Guid id,TranslationKeyRequest request, CancellationToken cancellationToken = default)
        {
            var keyRepo = unitOfWork.GetRepository<TranslationKey, Guid>();

            var key = await keyRepo.GetByIdAsync( new TranslationKeyByIdSpecification(id), cancellationToken);

            if (key is null)
                throw new KeyNotFoundException( $"Translation key '{id}' was not found.");

            // Validate request
            ValidateKeyRequest(request);

            var keyName = request.Key.Trim();
            var namespaceName = request.Namespace.Trim();

            var existing = await keyRepo.GetByIdAsync(
                new TranslationKeyByNameSpecification( keyName,namespaceName), cancellationToken);

            if (existing is not null && existing.Id != id)
                throw new InvalidOperationException(
                    $"Translation key '{namespaceName}.{keyName}' already exists.");

            mapper.Map(request, key);

            key.Key = keyName;
            key.Namespace = namespaceName;

            keyRepo.Update(key);

            await unitOfWork.SaveChangesAsync(cancellationToken);

            return mapper.Map<TranslationKeyAdminDto>(key);
        }
           
        public async Task<TranslationValueDto> UpdateTranslationAsync(Guid keyId, Guid languageid, UpdateTranslationRequest request, CancellationToken cancellationToken = default)
        {
            var keyRepo = unitOfWork.GetRepository<TranslationKey, Guid>();

            var key = await keyRepo.GetByIdAsync(new TranslationKeyByIdSpecification(keyId), cancellationToken);

            if (key is null)
                throw new KeyNotFoundException(
                    $"Translation key '{keyId}' was not found.");

           
            var translationrepo= unitOfWork.GetRepository<TranslationValue, Guid>();
            var translation = await translationrepo.GetByIdAsync(
                new TranslationValueByKeyAndLanguageSpecification( keyId, languageid), cancellationToken);

            if (translation is null)
            {
                translation = new TranslationValue
                {
                    KeyId = keyId,
                    LanguageId = languageid,
                    Value = request.Value.Trim(),
                    IsReviewed = true,
                    IsMachineTranslated = false,
                    UpdatedAt = DateTime.UtcNow,
                    CreatedAt = DateTime.UtcNow
                };

                translationrepo.Add(translation);
            }
            else
            {
                translation.Value = request.Value.Trim();
                translation.IsReviewed = true;
                translation.IsMachineTranslated = false;
                translation.UpdatedAt = DateTime.UtcNow;

                translationrepo.Update(translation);
            }

            await unitOfWork.SaveChangesAsync(cancellationToken);
            var cacheKey =$"translations:{languageid}";
            await _cache.RemoveAsync( cacheKey,cancellationToken);

            return mapper.Map<TranslationValueDto>(translation);
        }



        public async Task<IReadOnlyList<TranslationCoverageDto>> GetCoverageAsync(CancellationToken cancellationToken = default)
        {
            var languages = await unitOfWork.GetRepository<Language,Guid >().GetAllAsync(
                new AllLanguagesSpecification(),
                cancellationToken);

            var totalKeys = await unitOfWork.GetRepository<TranslationKey, Guid>().CountAsync( new TranslationKeysForCoverageSpecification(),cancellationToken);

            var translatedCounts = await unitOfWork.GetRepository<TranslationValue,Guid>().CountByAsync(
                new AllNonEmptyTranslationValuesSpecification(),
                value => value.LanguageId,
                cancellationToken);

            var reviewedCounts = await unitOfWork.GetRepository<TranslationValue, Guid>().CountByAsync(
                new AllReviewedTranslationValuesSpecification(),
                value => value.LanguageId,
                cancellationToken);

            return languages
     .Where(language => language.IsEnabled)
     .Select(language =>
     {
         translatedCounts.TryGetValue(language.Id, out var translated);
         reviewedCounts.TryGetValue(language.Id, out var reviewed);

         var coverage = mapper.Map<TranslationCoverageDto>(language);

         var missing = Math.Max(0, totalKeys - translated);

         return coverage with
         {
             TotalKeys = totalKeys,
             TranslatedKeys = translated,
             MissingKeys = missing,
             ReviewedTranslations = reviewed,

             CoveragePercentage = totalKeys == 0
                 ? 0
                 : Math.Round((decimal)translated / totalKeys * 100, 2),

             reviewPercentage = translated == 0
                 ? 0
                 : Math.Round((decimal)reviewed / translated * 100, 2)
         };
     })
     .ToList();
        }

        public async Task<MissingTranslationsResponseDto> GetMissingTranslationsAsync(Guid  languageid, string? @namespace = null, CancellationToken cancellationToken = default)
        {
            
            var language = await unitOfWork.GetRepository<Language,Guid>().GetByIdAsync(new LanguageByCodeSpecification(languageid), cancellationToken);

            if (language is null)
                throw new KeyNotFoundException(
                    $"Language  was not found.");

           
            var missingKeys = await unitOfWork.GetRepository<TranslationKey,Guid>().GetAllAsync(
                new MissingTranslationKeysSpecification(
                    language.Id,
                    @namespace),
                cancellationToken);

            var translations = mapper.Map<IReadOnlyList<MissingTranslationDto>>(missingKeys);


            return new MissingTranslationsResponseDto(
                language.Id,
                language.Code,
                translations.Count,
                translations
            );


        }


        private static void ValidateKeyRequest(TranslationKeyRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Key))
                throw new ArgumentException("Key is required.");

            if (string.IsNullOrWhiteSpace(request.Namespace))
                throw new ArgumentException("Namespace is required.");

            if (request.Key.Trim().Length > 200 ||
                request.Namespace.Trim().Length > 100)
                throw new ArgumentException(
                    "Key or Namespace exceeds its maximum length.");

            if (request.Description?.Length > 500)
                throw new ArgumentException(
                    "Description cannot exceed 500 characters.");
        }


    }
}

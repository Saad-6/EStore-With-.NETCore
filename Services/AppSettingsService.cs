using EStore.Data;
using EStore.DTOs;
using EStore.Entities;
using EStore.Exceptions;
using EStore.Interfaces;
using EStore.Models;
using LinqToDB;
using LinqToDB.Data;
using System.IO;

namespace EStore.Services
{
    public class AppSettingsService : IAppSettingsService
    {
        // Property to hold the base URL fetched during initialization
        public string BaseUrl { get; private set; }

        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogRepository _logger;
        private readonly AltDataContext _dataContext;
        private readonly FileHandler _fileHandler;
        private readonly int _deliverySettingsId;
        private const string DIRECTORY = "StaticFiles";
        private const string SUB_DIRECTORY = "images/site";
        // Response object used to send back the success/error response
        private Response response;

        // Constructor initializes necessary services and fetches base URL
        public AppSettingsService(IRepository<StoreSettingsEntity> siteSettings,
         AltDataContext dataContext,
         ILogRepository logger,
         IStaticIdsService staticIds,
         FileHandler fileHandler,
         IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
             //var baseUrl = siteSettings.GetAllAsync().Result;  // Fetch once during initialization
           //  BaseUrl = baseUrl.FirstOrDefault()?.URL ?? "Base URL not configured";
            _logger = logger;
            _dataContext = dataContext;
            _fileHandler = fileHandler;
            _deliverySettingsId = staticIds.DeliverySettingsId;
            response = new Response();

            var baseUrl = siteSettings.GetAllAsync().Result;
        BaseUrl = baseUrl.FirstOrDefault()?.URL;

        if (string.IsNullOrEmpty(BaseUrl))
        {
            var request = _httpContextAccessor.HttpContext?.Request;
            if (request != null)
            {
                BaseUrl = $"{request.Scheme}://{request.Host}";
            }
            else
            {
                BaseUrl = "http://localhost:3000";  // fallback if no HTTP context (e.g. background service)
            }
        }


        }

        public async Task<Response> SetUpStoreDetails(StoreSetupDto model)
        {
            
            return response;
        }

        // Adds or updates the active currency settings in the database
        public async Task<Response> AddOrUpdateActiveCurrencyAsync(CurrencyDTO currencyDTO)
        {
            using (var transaction = _dataContext.BeginTransaction())
            {
                try
                {
                    // Validate the input currencyDTO
                    if (currencyDTO == null)
                    {
                        response.Success = false;
                        throw new NullCurrencyException();
                    }

                    // Check for required fields in currencyDTO
                    if (string.IsNullOrWhiteSpace(currencyDTO.Symbol) || string.IsNullOrWhiteSpace(currencyDTO.Name))
                    {
                        response.Success = false;
                        response.Error = "Currency symbol or name cannot be null or empty.";
                        return response;
                    }

                    // Check if currency settings exist and add or update accordingly
                    if (!await CurrencySettingsExistAsync())
                    {
                        await _dataContext.InsertAsync(new CurrencyEntity
                        {
                            LeftOriented = currencyDTO.LeftOriented,
                            Symbol = currencyDTO.Symbol,
                            Name = currencyDTO.Name,
                        });
                    }
                    else
                    {
                        var currency = await _dataContext.Currencies.FirstOrDefaultAsync();

                        if (currency == null)
                            throw new NullCurrencyException();

                        // Update existing currency record
                        currency.LeftOriented = currencyDTO.LeftOriented;
                        currency.Symbol = currencyDTO.Symbol;
                        currency.Name = currencyDTO.Name;

                        await _dataContext.UpdateAsync(currency);
                    }

                    // Commit the transaction after changes
                    await transaction.CommitAsync();
                    return response;
                }
                catch (Exception ex)
                {
                    // Rollback the transaction if something goes wrong
                    await transaction.RollbackAsync();
                    await _logger.LogAsync(ex.Message);
                    response.Success = false;
                    response.Error = ex.Message;
                }
            }
            return response;
        }

        // Helper method to check if currency settings exist
        async Task<bool> CurrencySettingsExistAsync()
        {
            return await _dataContext.Currencies.AnyAsync();
        }

        // Updates delivery settings, including states, cities, and regions
        public async Task<Response> UpdateDeliverySettingsAsync(DeliveryDTO dto)
        {
            if (dto == null)
            {
                return new Response { Success = false, Error = "Delivery settings cannot be null." };
            }

            using (var transaction = _dataContext.BeginTransaction())
            {
                try
                {
                    // Get existing states from DB (including cities and regions)
                    var existingStates = await _dataContext.States
                        .LoadWith(s => s.Cities)
                        .ThenLoad(c => c.Regions)
                        .Where(s => s.DeliveryEntityId == _deliverySettingsId)
                        .ToListAsync();

                   // Separate Ids
                   var existingStateIds = existingStates.Select(state => state.Id).ToList();
                   var existingCitiesId = existingStates.SelectMany(state => state.Cities).Select(city => city.Id).ToList();
                   var existingRegionsId = existingStates.SelectMany(state => state.Cities).SelectMany(city => city.Regions).Select(region => region.Id).ToList();

                   // Delete  all on the basis of those Ids
                   await _dataContext.Regions.Where(entity => existingRegionsId.Contains(entity.Id)).DeleteAsync();
                   await _dataContext.Cities.Where(entity => existingCitiesId.Contains(entity.Id)).DeleteAsync();
                   await _dataContext.States.Where(entity => existingStateIds.Contains(entity.Id)).DeleteAsync();

                    // Insert 
                    foreach (var state in dto.States)
                    {
                        state.DeliveryEntityId = _deliverySettingsId;
                        var stateId = await _dataContext.InsertWithInt32IdentityAsync(state);

                        foreach(var city in state.Cities)
                        {
                            city.StateId = stateId;
                            var cityId = await _dataContext.InsertWithInt32IdentityAsync(city);
                            var regions = city.Regions;

                            if(regions?.Count > 0)
                            {
                                regions.ForEach(region => region.CityId = cityId);
                                await _dataContext.BulkCopyAsync(regions);

                            }

                        }
                    }

                    await transaction.CommitAsync();
                    return new Response { Success = true, Error = "Delivery settings updated successfully." };
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    await _logger.LogAsync(ex.Message);
                    return new Response { Success = false, Error = ex.Message };
                }
            }
        }


        // Fetches current delivery settings
        public async Task<DeliveryDTO> GetDeliverySettingsAsync()
        {
            try
            {
                // Load all states, cities, and regions from the database
                var states = await _dataContext.States
                                               .LoadWith(m => m.Cities)
                                               .ThenLoad(n => n.Regions)
                                               .Where(m => m.DeliveryEntityId == _deliverySettingsId)
                                               .ToListAsync();

                // Map the fetched data into DeliveryDTO
                var deliveryDTO = new DeliveryDTO
                {
                    States = states.Select(state => new StateEntity
                    {
                        Id = state.Id,
                        Name = state.Name,
                        DeliveryFeeAdjustment = state.DeliveryFeeAdjustment,
                        Cities = state.Cities.Select(city => new CityEntity
                        {
                            Id = city.Id,
                            Name = city.Name,
                            StateId = city.StateId,
                            DeliveryFeeAdjustment = city.DeliveryFeeAdjustment,
                            Regions = city.Regions.Select(region => new RegionEntity
                            {
                                Id = region.Id,
                                Name = region.Name,
                                CityId = region.CityId
                            }).ToList()
                        }).ToList()
                    }).ToList()
                };

                return deliveryDTO;
            }
            catch (Exception ex)
            {
                await _logger.LogAsync(ex.Message);
                throw new Exception("An error occurred while fetching delivery settings.", ex);
            }
        }

        // Fetches the current currency settings
        public async Task<CurrencyDTO> GetCurrencySettingsAsync()
        {
            try
            {
                // Fetch the active currency from the database
                var currency = await _dataContext.Currencies.FirstOrDefaultAsync();

                if (currency == null)
                {
                    // If no currency found, throw an exception
                    throw new NullCurrencyException();
                }

                // Map the currency entity to CurrencyDTO
                var currencyDTO = new CurrencyDTO
                {
                    Symbol = currency.Symbol,
                    Name = currency.Name,
                    LeftOriented = currency.LeftOriented
                };

                return currencyDTO;
            }
            catch (Exception ex)
            {
                await _logger.LogAsync(ex.Message);
                throw new Exception("An error occurred while fetching currency settings.", ex);
            }

        }
        public async Task<bool> IsSiteSetupComplete()
        {
          var settings = await GetGeneralSettingsAsync();
          return settings.IsSetupComplete;
        }

        public async Task<bool> IsEmailSetupComplete()
        {
            if (!await _dataContext.EmailConfiguration.AnyAsync())
            {
                return false;
            }
            return true;
        }

        public async Task SeedDefaultSettingsAsync()
        {
           await SeedDeliverySettingsAsync();
           await SeedIsSetupComplete();
        }
        async Task SeedIsSetupComplete()
        { 
            if (!await _dataContext.StoreSettings.AnyAsync())
            {
                await _dataContext.InsertAsync(new StoreSettingsEntity{ });
            }
        }

       async Task SeedDeliverySettingsAsync()
        {
            if (!await _dataContext.DeliverySettings.AnyAsync())
            {
                await _dataContext.InsertAsync(new DeliveryEntity { });
            }
        }

        public async Task<StoreSettingsEntity> AddOrUpdateGeneralSettingsAsync(StoreSettingsDTO dto)
        {
            try
            {
            var currentSettings = await BuildSettings();
            var isNew = currentSettings == null;

            if (isNew)
            {
                currentSettings = new StoreSettingsEntity();
            }
            string? logoUrl = null;
            string? faviconUrl = null;

            if (dto.Logo != null)
            {
                _fileHandler.DeleteFile(currentSettings.LogoURL); // Delete Existing Image if any
                var result = await _fileHandler.SaveFileAsync(dto.Logo, DIRECTORY, SUB_DIRECTORY);
                logoUrl = result.Data as string;
            }

            if (dto.Favicon != null)
            {
                _fileHandler.DeleteFile(currentSettings.FaviconURL); // Delete Existing Image if any
                var result = await _fileHandler.SaveFileAsync(dto.Favicon, DIRECTORY, SUB_DIRECTORY);
                faviconUrl = result.Data as string;
            }

            currentSettings.URL = dto.URL;
            currentSettings.SiteName = dto.SiteName;
            currentSettings.MaintenanceMode = dto.MaintenanceMode;
            currentSettings.LogoURL = logoUrl;
            currentSettings.FaviconURL = faviconUrl;
            currentSettings.GoogleFontsAPIKey = dto.GoogleFontsAPIKey;

            currentSettings.LogoURL = currentSettings.URL + '/' + currentSettings.LogoURL;
            currentSettings.FaviconURL = currentSettings.URL + '/' + currentSettings.FaviconURL;

            if (isNew)
            {
                await _dataContext.InsertAsync(currentSettings);
            }
            else
            {
                await _dataContext.UpdateAsync(currentSettings);
            }
            return currentSettings;
            }
            catch (Exception ex)
            {
                await _logger.LogAsync(ex.Message);
                return new StoreSettingsEntity();
            }



        }
        private async Task<StoreSettingsEntity> BuildSettings()
        {
            var storeSettings =  _dataContext.StoreSettings.ToList();
            if (storeSettings.Count != 1)
            {
                return null;
            }
            var settings = storeSettings.First();

            //settings.LogoURL = settings.URL + '/' + settings.LogoURL;
            //settings.FaviconURL = settings.URL + '/' + settings.FaviconURL;

            return settings;
        }

        public async Task<StoreSettingsEntity> GetGeneralSettingsAsync()
        {
            return await BuildSettings();
        }
    }
}

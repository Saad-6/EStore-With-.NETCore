using EStore.Data;
using EStore.DTOs;
using EStore.Entities;
using EStore.Exceptions;
using EStore.Interfaces;
using EStore.Models;
using EStore.Utility;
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
        private readonly IStaticIdsService _staticIds;
        private readonly IAltDataContext _dataContext;
        private readonly IFileHandler _fileHandler;
        private const string DIRECTORY = "StaticFiles";
        private const string SUB_DIRECTORY = "images/site";
        // Response object used to send back the success/error response
        private Response response = new();

        // Constructor initializes necessary services and fetches base URL
        public AppSettingsService( IRepository<StoreSettingsEntity> siteSettings, 
            IAltDataContext dataContext,
         ILogRepository logger,
         IStaticIdsService staticIds,
         IFileHandler fileHandler,
         IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
             //var baseUrl = siteSettings.GetAllAsync().Result;  // Fetch once during initialization
           //  BaseUrl = baseUrl.FirstOrDefault()?.URL ?? "Base URL not configured";
            _logger = logger;
            _dataContext = dataContext;
            _fileHandler = fileHandler;
            _staticIds = staticIds;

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
            using(var transaction = _dataContext.BeginTransaction())
            {
                try
                {
                    var allSettings = await _dataContext.StoreSettings.ToListAsync();
                    if(allSettings.Count != 1)
                    {
                        response.Success = false;
                        response.Error = "Multiple Settings found";
                        return response;
                    }
                    var settings = allSettings.First();

                    settings.SiteName = model.SiteName;

                    if(!string.IsNullOrEmpty(model.GoogleFontApiKey))
                    {
                        settings.GoogleFontsAPIKey = model.GoogleFontApiKey;
                    }

                    if (!string.IsNullOrEmpty(model.Domain))
                    {
                        settings.URL = model.Domain;
                    }

                    if(model.Logo != null)
                    {
                        string logoUrl =  (await _fileHandler.SaveFileAsync(model.Logo, DIRECTORY, SUB_DIRECTORY)).Data as string ?? "";
                        settings.LogoURL = logoUrl;
                    }

                    if (model.Favicon != null)
                    {
                        string faviconUrl = (await _fileHandler.SaveFileAsync(model.Favicon, DIRECTORY, SUB_DIRECTORY)).Data as string ?? "";
                        settings.FaviconURL = faviconUrl;
                    }

                    // Handle Currency
                    if(! await _dataContext.Currencies.AnyAsync())
                    {
                        var currencyName = Helper.GetCurrencyNameBySymbol(model.Currency, Helper.CURRENCIES_PATH);

                        // Get the currency code from the JSON file based on the symbol
                        var currencies = Helper.GetSimplifiedCurrencies(Helper.CURRENCIES_PATH);
                        var matchingCurrency = currencies.FirstOrDefault(c => c.Symbol == model.Currency);
                        var currencyCode = matchingCurrency?.Key ?? model.Currency;

                        var currencyId = await _dataContext.InsertWithInt32IdentityAsync(new CurrencyEntity
                        {
                            Code = currencyCode,
                            Symbol = model.Currency,
                            Name = currencyName,
                            LeftOriented = model.CurrencyLeftOriented
                        });

                        Console.WriteLine($"Inserted currencyId: {currencyId}");

                        var currency = await _dataContext.Currencies.FirstOrDefaultAsync(x => x.Id == currencyId);
                        Console.WriteLine($"Fetched currency back: {currency?.Name}");

                        settings.CurrencyEntityId = currencyId;
                    }

                    // Handle Delivery
                    var deliverySettings = await _dataContext.DeliverySettings.FirstOrDefaultAsync();
                    deliverySettings.StandardDeliveryFee = (decimal)model.StandardDeliveryFee;
                    deliverySettings.StandardDeliveryTime = model.StandardDeliveryDays;
                    await _dataContext.UpdateAsync(deliverySettings);
                    // Handle Email
                    var emailDataNotNull = Helper.IsNotNullOrEmptyListOfString(model.EmailAddress, model.EmailPassword, model.EmailServer);
                    if (emailDataNotNull)
                    {
                        var emailConfiguration = new EmailConfigurationEntity
                        {
                            Email = model.EmailAddress,
                            Password = model.EmailPassword,
                            Port = model.EmailPort,
                            Server = model.EmailServer
                        };
                        await _dataContext.InsertAsync(emailConfiguration);
                        settings.IsEmailSetupComplete = true;
                    }

                    // Handle Payment Gateway
                    if (Helper.IsNotNullOrEmptyListOfString(model?.PaymentSecretKey, model?.PaymentGatewayName, model.PaymentPublicKey))
                    {
                        var paymentGateway = new PaymentGatewayEntity
                        {
                            CreatedAt = DateTime.UtcNow,
                            UpdatedAt = DateTime.UtcNow,
                            IsActive = true,
                            SecretKey = model.PaymentSecretKey,
                            PublicKey = model.PaymentPublicKey,
                            Name = model.PaymentGatewayName,
                            WebhookSecret = model.PaymentWebhookSecret ?? ""
                        };
                        await _dataContext.InsertAsync(paymentGateway);
                        settings.EPaymentSetup = true;
                    }

                    // Create Admin Account
                    if (!Helper.IsNotNullOrEmptyListOfString(model.AdminEmail, model.AdminUsername, model.AdminPassword))
                    {
                        throw new Exception("Admin account details cannot be empty");
                    }
                    var role = await _dataContext.Roles.FirstOrDefaultAsync(m => m.Role == "Admin");
                    var user = new UserEntity();
                    user.SignUp(model.AdminUsername, model.AdminEmail, model.AdminPassword);
                    user.RoleId = role.Id;
                    user.EmailConfirmed = false;
                    var result = await _dataContext.InsertAsync(user);
                    settings.IsSetupComplete = true;
                    await _dataContext.UpdateAsync(settings);
                    await transaction.CommitAsync();
                }
                catch(Exception ex)
                {
                    await transaction.RollbackAsync();
                    await _logger.LogAsync(ex.ToString());
                    response.Success = false;
                    response.Error = ex.Message;
                }
            }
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

                    // If Code is not provided, look it up from currencies.json based on Name
                    if (string.IsNullOrWhiteSpace(currencyDTO.Code))
                    {
                        var currencies = Helper.GetSimplifiedCurrencies(Helper.CURRENCIES_PATH);
                        var matchingCurrency = currencies.FirstOrDefault(c =>
                            string.Equals(c.Name, currencyDTO.Name, StringComparison.OrdinalIgnoreCase));

                        if (matchingCurrency != null)
                        {
                            currencyDTO.Code = matchingCurrency.Key;
                        }
                        else
                        {
                            response.Success = false;
                            response.Error = "Currency code could not be determined from the provided name.";
                            return response;
                        }
                    }

                    // Check if currency settings exist and add or update accordingly
                    if (!await CurrencySettingsExistAsync())
                    {
                        await _dataContext.InsertAsync(new CurrencyEntity
                        {
                            Code = currencyDTO.Code,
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
                        currency.Code = currencyDTO.Code;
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
                    await _logger.LogAsync(ex.ToString());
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
                    await transaction.CommitAsync();
                    return new Response { Success = true, Error = "Delivery settings updated successfully." };
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    await _logger.LogAsync(ex.ToString());
                    return new Response { Success = false, Error = ex.Message };
                }
            }
        }


        // Fetches current delivery settings
        public async Task<DeliveryDTO> GetDeliverySettingsAsync()
        {
            try
            {
                var deliverySettingsId = await _staticIds.GetDeliverySettingsIdAsync();
                var deliverySettings = await  _dataContext.DeliverySettings.FirstOrDefaultAsync(m=> m.Id == deliverySettingsId);
                var deliveryDTO = new DeliveryDTO()
                {
                    StandardDays = deliverySettings.StandardDeliveryTime,
                    StandardFee = deliverySettings.StandardDeliveryFee
                };

                return deliveryDTO;
            }
            catch (Exception ex)
            {
                await _logger.LogAsync(ex.ToString());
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
                    Code = currency.Code,
                    Symbol = currency.Symbol,
                    Name = currency.Name,
                    LeftOriented = currency.LeftOriented
                };

                return currencyDTO;
            }
            catch (Exception ex)
            {
                await _logger.LogAsync(ex.ToString());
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
            var settings = await GetGeneralSettingsAsync();
            return settings.IsEmailSetupComplete;
        }
        public async Task<bool> ActivateEmailSetup()
        {
            try
            {
                var settings = await GetGeneralSettingsAsync();
                settings.IsEmailSetupComplete = true;
                await _dataContext.UpdateAsync(settings);
                return settings.IsEmailSetupComplete;
            }
            catch (Exception ex)
            {
                await _logger.LogAsync(ex.ToString());
                return false;
            }
        }

        public async Task<bool> EPaymentIsConfiguredAsync()
        {
            var settings = await GetGeneralSettingsAsync();
            return settings.EPaymentSetup;
        }

        public async Task DisableEPaymentMethodAsync()
        {
            try
            {
                var paymentMethodId = await _staticIds.GetPaymentMethodIdAsync();
                var paymentMethod = await _dataContext
                    .PaymentGateways
                    .FirstOrDefaultAsync(m => m.Id == paymentMethodId);
                if (paymentMethod == null)
                {
                    return;
                }

                var settings = await GetGeneralSettingsAsync();
                settings.EPaymentSetup = false;
                paymentMethod.IsActive = false;
                await _dataContext.UpdateAsync(paymentMethod);
                await _dataContext.UpdateAsync(settings);

            }
            catch (Exception ex)
            {
                await _logger.LogAsync(ex.ToString()); 
            }
        }

        public async Task DisableSmtpEmailAsync()
        {
            try
            {
                var emailConfigId = await _staticIds.GetEmailConfigurationIdAsync();
                var emailConfig = await _dataContext
                    .EmailConfiguration
                    .FirstOrDefaultAsync(m => m.Id == emailConfigId);
                if (emailConfig == null)
                {
                    return;
                }

                await _dataContext.DeleteAsync(emailConfig);
                var settings = await GetGeneralSettingsAsync();
                settings.IsEmailSetupComplete = false;
                await _dataContext.UpdateAsync(settings);

            }
            catch (Exception ex)
            {
                await _logger.LogAsync(ex.ToString()); 
            }

        }

        public async Task SeedDefaultSettingsAsync()
        {
           await SeedDeliverySettingsAsync();
           await SeedStoreSettingsAsync();
        }
        async Task SeedStoreSettingsAsync()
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
                currentSettings.MaintenanceMode = dto.MaintenanceMode ?? false;
                currentSettings.LogoURL = logoUrl;
                currentSettings.FaviconURL = faviconUrl;
                currentSettings.GoogleFontsAPIKey = dto.GoogleFontsAPIKey;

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
                await _logger.LogAsync(ex.ToString());
                return new StoreSettingsEntity();
            }



        }
        private async Task<StoreSettingsEntity> BuildSettings()
        {
            var storeSettings = await _dataContext.StoreSettings.ToListAsync();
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

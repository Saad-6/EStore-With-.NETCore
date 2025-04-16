using EStore.Data;
using EStore.DTOs;
using EStore.Entities;
using EStore.Exceptions;
using EStore.Interfaces;
using EStore.Models;
using LinqToDB;

namespace EStore.Services
{
    public class AppSettingsService : IAppSettingsService
    {
        // Property to hold the base URL fetched during initialization
        public string BaseUrl { get; private set; }

        private readonly AltDataContext _dataContext;
        private readonly ILogRepository _logger;
        private int _deliverySettingsId;
        // Response object used to send back the success/error response
        private Response response;

        // Constructor initializes necessary services and fetches base URL
        public AppSettingsService(IRepository<StoreSettingsEntity> siteSettings, AltDataContext dataContext, ILogRepository logger, IStaticIdsService staticIds)
        {
            var baseUrl = siteSettings.GetAllAsync().Result;  // Fetch once during initialization
            BaseUrl = baseUrl.FirstOrDefault()?.URL ?? throw new Exception("Base URL not configured");
            _logger = logger;
            _dataContext = dataContext;
            _deliverySettingsId = staticIds.DeliverySettingsId;
            response = new Response();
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
            if (dto == null || !dto.States.Any())
            {
                return new Response { Success = false, Error = "Invalid delivery settings." };
            }

            using (var transaction = _dataContext.BeginTransaction())
            {
                try
                {
                    // Load all states, cities, and regions from the database
                    var states = await _dataContext.States
                                                   .LoadWith(m => m.Cities)
                                                   .ThenLoad(n => n.Regions)
                                                   .Where(m=>m.DeliveryEntityId == _deliverySettingsId)
                                                   .ToListAsync();

                    foreach (var state in states)
                    {
                        var newState = dto.States.FirstOrDefault(s => s.Id == state.Id);
                        if (newState != null)
                        {
                            // Update state information
                            state.Name = newState.Name;
                            state.DeliveryFeeAdjustment = newState.DeliveryFeeAdjustment;
                            await _dataContext.UpdateAsync(state);

                            // Update cities and regions
                            foreach (var city in state.Cities)
                            {
                                var newCity = newState.Cities.FirstOrDefault(c => c.Id == city.Id);
                                if (newCity != null)
                                {
                                    city.Name = newCity.Name;
                                    city.DeliveryFeeAdjustment = newCity.DeliveryFeeAdjustment;
                                    await _dataContext.UpdateAsync(city);
                                }
                                else
                                {
                                    // Delete city if no longer in the DTO
                                    await _dataContext.DeleteAsync(city);
                                }

                                // Update or delete regions
                                foreach (var region in city.Regions)
                                {
                                    var newRegion = newCity.Regions.FirstOrDefault(r => r.Id == region.Id);
                                    if (newRegion != null)
                                    {
                                        region.Name = newRegion.Name;
                                        await _dataContext.UpdateAsync(region);
                                    }
                                    else
                                    {
                                        await _dataContext.DeleteAsync(region);
                                    }
                                }
                            }

                            // Add new cities and regions if they don't exist
                            foreach (var newCity in newState.Cities.Where(c => !state.Cities.Any(e => e.Id == c.Id)))
                            {
                                var cityEntity = new CityEntity { Name = newCity.Name, StateId = state.Id };
                                await _dataContext.InsertAsync(cityEntity);

                                foreach (var region in newCity.Regions)
                                {
                                    var regionEntity = new RegionEntity { Name = region.Name, CityId = cityEntity.Id };
                                    await _dataContext.InsertAsync(regionEntity);
                                }
                            }
                        }
                    }

                    // Commit transaction after successful update
                    await transaction.CommitAsync();
                    return new Response { Success = true, Error = "Delivery settings updated successfully." };
                }
                catch (Exception ex)
                {
                    // Rollback transaction if any error occurs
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

        public async Task SeedDeliverySettingsAsync()
        {
            if (!await _dataContext.DeliverySettings.AnyAsync())
            {
                await _dataContext.InsertAsync(new DeliveryEntity { });
            }
        }
    }
}

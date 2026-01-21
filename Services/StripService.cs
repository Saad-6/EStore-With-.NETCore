
using EStore.DTOs;
using EStore.Entities;
using EStore.Interfaces;
using EStore.Models;
using LinqToDB;

namespace EStore.Services;

public class StripService : IStripService
{
    private readonly IAltDataContext _context;
    private readonly ILogRepository _logRepository;
    private readonly IStaticIdsService _staticIds;
    Response response = new();
    public StripService(IAltDataContext context, IStaticIdsService staticIdsService, ILogRepository logRepository)
    {
        _context = context;
        _staticIds  = staticIdsService;
        _logRepository = logRepository;
    }

    public async Task<Response> AddStripText(string stripText)
    {
        if (string.IsNullOrEmpty(stripText))
        {
            response.Error = "Strip Text Cannot be empty";
            response.Success = false;
            return response;
        }
        try
        {
            var stripId = await _staticIds.GetStripIdAsync();
            var stripTextEntity = new StripTextEntity
            {
                Text = stripText,
                StripId = stripId
            };
            await _context.InsertAsync(stripTextEntity);
        }
        catch (Exception ex)
        {
            await Log(ex.ToString());
        }

        return response;

    }

    public async Task<Response> DeleteStripText(int stripTextId)
    {
        try
        {
          var stripText = await _context.StripTexts.FirstOrDefaultAsync(m=>m.Id == stripTextId);

          if(stripText == null)
          {
                response.Success=false;
                response.Error = "Strip Text Not Found";
          }
          else
          {
                await _context.DeleteAsync(stripText);
          }
        }
        catch (Exception ex)
        {
            await Log(ex.ToString());
        }
        return response;
    }

    public async Task<StripDTO> GetStrip()
    {
        try
        {
            var stripId = await _staticIds.GetStripIdAsync();
            var strip = await _context.TopStrips.FirstOrDefaultAsync(m => m.Id == stripId);
            var stripTexts = await _context.StripTexts.Where(m => m.StripId == stripId).ToListAsync();
           
            return new StripDTO
            {
                BackgroundColor = strip.BackgroundColor,
                TextColor = strip.TextColor,
                IsActive = strip.IsActive,
                Texts = stripTexts,
                Id = strip.Id,
            };
            
        }
        catch(Exception ex)
        {
            await Log(ex.ToString());
        }
        return new StripDTO();
    }
    public async Task<Response> UpdateStrip(TopStripEntity strip)
    {
        try
        {
            var stripInDb = await _context.TopStrips.FirstOrDefaultAsync(m => m.Id == strip.Id);

            if (stripInDb == null)
            {
                response.Success = false;
                response.Error = "Strip Not Found";
            }
            else
            {
                var result = await _context.TopStrips
                    .Where(m => m.Id == strip.Id)
                    .Set(s => s.BackgroundColor, strip.BackgroundColor)
                    .Set(s => s.TextColor, strip.TextColor)
                    .Set(s => s.IsActive, strip.IsActive)
                    .UpdateAsync();

                if (result == 0)
                {
                    response.Success = false;
                    response.Error = "Strip Not Found";
                }
                else
                {
                    response.Success = true;
                }
            }
        }
        catch (Exception ex)
        {
            await Log(ex.ToString());
        }
        return response;
    }

    public async Task<Response> UpdateStripText(string stripText, int stripTextId)
    {
        try
        {
            var result = await _context.StripTexts
                .Where(m => m.Id == stripTextId)
                .Set(s => s.Text, stripText)
                .UpdateAsync();

            if (result == 0)
            {
                response.Success = false;
                response.Error = "Strip Text Not Found";
            }
        }
        catch (Exception ex)
        {
            await Log(ex.ToString());
        }
        return response;
    }
    public async Task SeedTopStripAsync()
    {
         await _context.InsertWithInt32IdentityAsync(new TopStripEntity
        {
            TextColor = "text-white",
            BackgroundColor = "bg-slate-900 dark:bg-slate-700",
            IsActive = false,

        });
    }

    async Task Log(string log)
    {
        response.Error = log;
        response.Success = false;
        await _logRepository.LogAsync(log);
    }
}

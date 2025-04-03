using EStore.Data;
using EStore.DTOs;
using EStore.Entities;
using EStore.Interfaces;
using EStore.Models;
using LinqToDB;

namespace EStore.Services;

public class StripService : IStripService
{
    private readonly AltDataContext _context;
    private readonly ILogRepository _logRepository;
    private int _stripId;
    Response response = new();
    public StripService(AltDataContext context, IStaticIdsService staticIdsService, ILogRepository logRepository)
    {
        _context = context;
        _stripId = staticIdsService.StripId;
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
            if (_stripId == 0)
            {
                await InitializeStrip();
            }

            var stripTextEntity = new StripTextEntity
            {
                Text = stripText,
                StripId = _stripId
            };
            await _context.InsertAsync(stripTextEntity);
        }
        catch (Exception ex)
        {
            await Log(ex.Message);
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
            await Log(ex.Message);
        }
        return response;
    }

    public async Task<StripDTO> GetStrip()
    {
        try
        {
            if(_stripId == 0)
            {
                await InitializeStrip();
            }
            var strip = await _context.TopStrips.FirstOrDefaultAsync(m => m.Id == _stripId);
            var stripTexts = await _context.StripTexts.Where(m => m.StripId == _stripId).ToListAsync();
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
            await Log(ex.Message);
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
                stripInDb.BackgroundColor = strip.BackgroundColor;
                stripInDb.TextColor = strip.TextColor;
                stripInDb.IsActive = strip.IsActive;
                await _context.UpdateAsync(stripInDb);
            }
        }
        catch (Exception ex)
        {
            await Log(ex.Message);
        }
        return response;
    }

    public async Task<Response> UpdateStripText(string stripText, int stripTextId)
    {
        try
        {
            var stripTextInDb = await _context.StripTexts.FirstOrDefaultAsync(m => m.Id == stripTextId);

            if (stripTextInDb == null)
            {
                response.Success = false;
                response.Error = "Strip Text Not Found";
            }
            else
            {
                stripTextInDb.Text = stripText;
                await _context.UpdateAsync(stripTextInDb);
            }
        }
        catch (Exception ex)
        {
            await Log(ex.Message);
        }
        return response;
    }
    async Task InitializeStrip()
    {
        _stripId = await _context.InsertWithInt32IdentityAsync(new TopStripEntity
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

using EStore.DTOs;
using EStore.Entities;
using EStore.Models;
using System.Text;

namespace EStore.Interfaces;

public interface IStripService
{
    Task<Response> AddStripText(string stripText);
    Task SeedTopStripAsync();
    Task<Response> UpdateStripText(string stripText, int stripTextId); 
    Task<Response> DeleteStripText(int stripTextId);
    Task<Response> UpdateStrip(TopStripEntity strip);
    Task<StripDTO> GetStrip();
}


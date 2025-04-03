using EStore.DTOs;
using EStore.Entities;

namespace EStore.Interfaces;

public interface IFontService
{
    Task<FontEntity> GetActiveFontAsync();
    Task ActivateFontAsync(FontActivateDTO model);
}

using EStore.Data;
using EStore.DTOs;
using EStore.Entities;
using EStore.Interfaces;
using LinqToDB;

namespace EStore.Services;

public class FontService : IFontService
{
    private readonly IAltDataContext _context;

    public FontService(IAltDataContext context)
    {
        _context = context;
    }

    public async Task<FontEntity> GetActiveFontAsync()
    {
        return await _context.Fonts.FirstOrDefaultAsync(f => f.IsActive);
    }

    public async Task ActivateFontAsync(FontActivateDTO model)
    {
        // Deactivate all current fonts
        var activeFonts = await _context.Fonts.Where(f => f.IsActive).ToListAsync();
        foreach (var font in activeFonts)
        {
            font.IsActive = false;
            await _context.UpdateAsync(font);
        }

        // Check if the font already exists
        var existingFont = await _context.Fonts.FirstOrDefaultAsync(f => f.Family == model.Family);

        if (existingFont != null)
        {
            // Update existing font
            existingFont.Category = model.Category;
            existingFont.Variants = model.Variants;
            existingFont.Subsets = model.Subsets;
            existingFont.Files = model.Files;
            existingFont.IsActive = true;
            existingFont.LastUpdated = DateTime.UtcNow;

            await _context.UpdateAsync(existingFont);
        }
        else
        {
            // Create new font
            var newFont = new FontEntity
            {
                Family = model.Family,
                Category = model.Category,
                Variants = model.Variants,
                Subsets = model.Subsets,
                Files = model.Files,
                IsActive = true,
                LastUpdated = DateTime.UtcNow
            };

            await _context.InsertAsync(newFont);
        }
    }
}

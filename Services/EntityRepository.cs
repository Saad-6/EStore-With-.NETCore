using EStore.Data;
using EStore.Interfaces;
using EStore.Models;
using LinqToDB;
using LinqToDB.Data;


namespace EStore.Services;

public class EntityRepository<T> : IRepository<T> where T : BaseEntity
{
    private readonly IAltDataContext _dbContext;
    readonly ITable<T> _dbSet;
    private readonly ILogRepository _logger;
    public EntityRepository(IAltDataContext dbContext, ILogRepository logger)
    {
        _dbContext = dbContext;
        _logger = logger;
        _dbSet = _dbContext.GetTable<T>();
    }
    public async Task<Response> BulkSaveAsync(List<T> entities)
    {
        try
        {
            await _dbContext.BulkCopyAsync(entities);
        }
        catch (Exception ex)
        {
            await _logger.LogAsync(ex.Message);
            return new Response { Success = false, Error = ex.Message };
        }
        return new Response { Success = true };
    }

    public async Task<Response> DeleteAsync(T entity)
    {
        try
        {
            await _dbContext.DeleteAsync(entity);
        }
        catch (Exception ex)
        {
            await _logger.LogAsync(ex.Message);
            return new Response { Error = ex.Message, Success = false };

        }
        return new Response { Success = true };
    }

    public async Task<List<T>> GetAllAsync()
    {
        try
        {
            var list = await _dbSet.ToListAsync();
            return list ?? new List<T>(); ;
        }
        catch (Exception ex)
        {
            await _logger.LogAsync(ex.Message);
            throw new Exception(ex.Message, ex);
        }
         
    }
    public async Task<List<T>> GetAllAsync(int pageNumber = 1, int pageSize = 10)
    {
        try
        {
            int index = (pageNumber - 1) * pageSize;
            var list = await _dbContext.GetTable<T>().Skip(index).Take(pageSize).ToListAsync();
            return list ?? new List<T>();
        }
        catch (Exception ex)
        {
            await _logger.LogAsync(ex.Message);
            throw new Exception(ex.Message, ex);
        }
    }

    public async Task<T> GetById(int id)
    {
        try
        {
            return await _dbSet.FirstOrDefaultAsync(e => e.Id == id);
        }
        catch (Exception ex)
        {
            await _logger.LogAsync(ex.Message);
            throw new Exception(ex.Message, ex);
        }
        
    }

    public async Task<Response> SaveAsync(T entity)
    {
        
        try
        {
            await _dbContext.InsertAsync(entity);
            return new Response { Success = true };
        }
        catch (Exception ex)
        {
            await _logger.LogAsync(ex.Message);
            return new Response { Error = ex.Message, Success = false };
        }
        
    }

    public async Task<int> SaveAndGetIdAsync(T entity)
    {
        try
        {
            return await _dbContext.InsertWithInt32IdentityAsync(entity);
        }
        catch (Exception ex)
        {
            await _logger.LogAsync(ex.Message);
            throw new Exception(ex.Message, ex);
        }
    }

    public async Task<Response> UpdateAsync(T entity)
    {
        try
        {
            await _dbContext.UpdateAsync(entity);
            return new Response { Success = true };
        }
        catch (Exception ex)
        {
            await _logger.LogAsync(ex.Message);
            return new Response { Error = ex.Message, Success = false };
        }
    }

    public async Task<T> FirstOrDefaultAsync()
    {
        try
        {
            return await _dbSet.FirstOrDefaultAsync();
        }
        catch (Exception ex)
        {
            await _logger.LogAsync(ex.Message);
            throw new Exception(ex.Message, ex);
        }
    }
}

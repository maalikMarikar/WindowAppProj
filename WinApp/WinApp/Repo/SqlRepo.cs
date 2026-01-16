using Microsoft.EntityFrameworkCore;
using WinApp.DTO;

namespace WinApp.Repo;

public class SqlRepo
{
    private readonly AppDbContext _context;

    public SqlRepo(AppDbContext _context) => this._context = _context;

    public async Task AddPerson(Person person)
    {
        await _context.Users.AddAsync(person);
        await _context.SaveChangesAsync();
    }
    
    public async Task<List<string>> GetAllRegNumbers()
    {
        return await _context.Users
            .Select(p => p.RegNo)
            .ToListAsync();
    }
    public async Task<Person?> GetPersonByRegNo(string regNo)
    {
        return await _context.Users.FirstOrDefaultAsync(p => p.RegNo == regNo);
    }

    public async Task UpdatePerson(Person updatedPerson)
    {
        var existing = await _context.Users.FirstOrDefaultAsync(p => p.RegNo == updatedPerson.RegNo);
    
        if (existing != null)
        {
            _context.Entry(existing).CurrentValues.SetValues(updatedPerson);
            
            _context.Entry(existing).Property("Id").IsModified = false; 
        
            await _context.SaveChangesAsync();
        }
    }
    
    public async Task DeletePerson(string regNo)
    {
        var person = await _context.Users.FirstOrDefaultAsync(p => p.RegNo == regNo);
        if (person != null)
        {
            _context.Users.Remove(person);
            await _context.SaveChangesAsync();
        }
    }
}
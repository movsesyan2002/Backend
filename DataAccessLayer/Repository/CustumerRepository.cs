using System.ComponentModel.DataAnnotations;
using Car.Model.Interfaces;
using Car.Model.Models;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Repository;

public class CustumerRepository : Repository<CustumerModel> , ICustumerRepository
{
    public CustumerRepository(CarShowRoomDbContext context) : base(context) {}

    public async Task<CustumerModel> GetCustemerOrdersByIdAsync(int id)
    {
        return await _context.Custumers.Where(c => c.Id == id).Include(o => o.Orders)
            .Include(c => c.Profile).FirstOrDefaultAsync();
    }

    public async Task<CustumerModel> GetByPhone([Phone]string phonenumber)
    {
        return await _context.Custumers.Where(c => c.PhoneNumber == phonenumber).FirstOrDefaultAsync();
    }


    public async Task<CustumerModel> GetFullInfoAsync(int id)
    {
        return await _context.Custumers.Include(p => p.Profile)
            .Include(o => o.Orders).
            ThenInclude(c => c.Car).
            Where(c => c.Id == id).FirstOrDefaultAsync();
    }

    
    
}
using Car.Model.Interfaces;
using Car.Model.Models;

namespace DataAccessLayer.Repository;

public class CustumerProfileRepository : Repository<CustumerProfileModel>, ICustumerProfileRepository
{
    public CustumerProfileRepository(CarShowRoomDbContext context) : base(context) {}
}
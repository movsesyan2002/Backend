using System.ComponentModel.DataAnnotations;
using Car.Model.Models;

namespace Car.Model.Interfaces
{
    public interface ICustumerRepository: IRepository<CustumerModel>
    {
        Task<CustumerModel> GetCustemerOrdersByIdAsync(int id);
        Task<CustumerModel> GetByPhone([Phone] string phonenumber);
        Task<CustumerModel> GetFullInfoAsync(int id);
    }
}
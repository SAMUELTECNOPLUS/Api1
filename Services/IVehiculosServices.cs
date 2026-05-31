using aplicacion1.Models;

namespace aplicacion1.Services
{
    public interface IVehiculosServices
    {
        Task<List<Vehiculo>> AllUsers();
        Task<int> AddUser(Vehiculo vehiculo);
        Task<int> UpdateUser(Vehiculo vehiculo);
        Task<int> DeleteUser(int vehiculo);



    }
}

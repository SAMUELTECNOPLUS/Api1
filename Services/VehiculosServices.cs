using aplicacion1.Models;
using Microsoft.EntityFrameworkCore;

namespace aplicacion1.Services
{
    public class VehiculosServices : IVehiculosServices
    {

        private readonly GestionVehiculosContext _Context;
        public VehiculosServices(GestionVehiculosContext context)
        {
            _Context = context;
        }

        public async Task<List<Vehiculo>> AllUsers(){
            return await _Context.Vehiculos.ToListAsync();
        }

        public async Task<int> AddUser(Vehiculo vehiculo)
        {
            await _Context.Vehiculos.AddAsync(vehiculo);
            int filasAfectadas = await _Context.SaveChangesAsync();
            return filasAfectadas;
        }
        public async Task<int> UpdateUser(Vehiculo vehiculo)
        {
            var vehiculoExiste = await _Context.Vehiculos.FindAsync(vehiculo.Id);

            if (vehiculoExiste == null)
            {
                return 0;
            }
            vehiculoExiste.Marca = vehiculo.Marca;
            vehiculoExiste.Modelo = vehiculo.Modelo;
            vehiculoExiste.Placa = vehiculo.Placa;
            vehiculoExiste.Estado = vehiculo.Estado;
            vehiculoExiste.Price = vehiculo.Price;
            vehiculoExiste.Age = vehiculo.Age;

            return await _Context.SaveChangesAsync();
        }

        public async Task<int> DeleteUser(int id)
        {
            var vehiculoEncontrado = await _Context.Vehiculos.FindAsync(id);

            if(vehiculoEncontrado != null)
            {
                _Context.Vehiculos.Remove(vehiculoEncontrado);
                return await _Context.SaveChangesAsync();
            }
            return 0;
        }
     }
}

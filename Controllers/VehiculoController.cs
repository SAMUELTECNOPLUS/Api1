using aplicacion1.Models;
using aplicacion1.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace aplicacion1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VehiculoController : ControllerBase
    {

        private readonly IVehiculosServices _services;

        public VehiculoController(IVehiculosServices service)
        {
            _services = service;
        }

        [HttpGet]
        [Route("Listado")]
        public async Task<IActionResult> ListadoUsers()
        {
            var usuario = await _services.AllUsers();
            return Ok(usuario);
        }

        [HttpPost]
        [Route("Agregar")]
        public async Task<IActionResult> AddUser([FromBody] Vehiculo vehiculo)
        {
            var filas = await _services.AddUser(vehiculo);
            return Ok(filas);
        }

        [HttpPut]
        [Route("Actualizar")]
        public async Task<IActionResult> UpdateUsers([FromBody] Vehiculo vehiculo)
        {
            var filas = await _services.UpdateUser(vehiculo);

            if (filas == 0)
            {
                return NotFound();
            }
            return Ok(filas);
        }

        [HttpDelete]
        [Route("Eliminar")]
        public async Task<IActionResult> Eliminar([FromBody] int id)
        {
            var verificar = await _services.DeleteUser(id);

            if(verificar == 0)
            {
                return NotFound();
            }
            return Ok(verificar);
        }


    }
}

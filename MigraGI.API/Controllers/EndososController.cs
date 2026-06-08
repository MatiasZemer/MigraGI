using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using MigraGI.Application;

namespace MigraGI.API.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class EndososController : ControllerBase
    {
        // Variable privada para guardar la referencia de nuestro servicio
        private readonly IEndosoService _endosoService;

        /// <summary>
        /// Constructor del controlador. .NET se encarga de pasarnos automáticamente 
        /// una instancia del servicio configurado.
        /// </summary>
        public EndososController(IEndosoService endosoService)
        {
            _endosoService = endosoService;
        }

        [HttpPost]
        public async Task<IActionResult> GenerarEndoso([FromBody] PropuestaEndosoDto propuestaDto)
        {
            if (propuestaDto == null)
            {
                return BadRequest("Los datos de la propuesta están vacíos o mal formateados.");
            }

            // Llamamos de forma asíncrona a nuestro servicio de la capa de Aplicación
            string procesoId = await _endosoService.ProcesarEndosoAsync(propuestaDto);

            return Accepted(new { 
                Id = procesoId, 
                Mensaje = $"Propuesta {propuestaDto.NumeroPropuesta} encolada exitosamente mediante el Servicio de Aplicación." 
            });
        }
    }
}
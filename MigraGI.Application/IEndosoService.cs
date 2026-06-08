using System.Threading.Tasks;

namespace MigraGI.Application
{
    /// <summary>
    /// Contrato que define las operaciones de negocio disponibles para los Endosos.
    /// Es como la definición de los parámetros de enlace de una subrutina.
    /// </summary>
    public interface IEndosoService
    {
        /// <summary>
        /// Recibe la propuesta de endoso, la procesa y la encola en el sistema.
        /// </summary>
        /// <param name="propuestaDto">Datos de la propuesta de entrada.</param>
        /// <returns>El identificador único del proceso generado de forma asíncrona.</returns>
        Task<string> ProcesarEndosoAsync(PropuestaEndosoDto propuestaDto);
    }
}
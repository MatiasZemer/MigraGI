using System;
using System.Threading.Tasks;

namespace MigraGI.Application
{
    /// <summary>
    /// Implementación real del servicio de endosos. 
    /// Aquí es donde más adelante mapearemos la JCL/Stored Procedure transaccional.
    /// </summary>
    public class EndosoService : IEndosoService
    {
        public async Task<string> ProcesarEndosoAsync(PropuestaEndosoDto propuestaDto)
        {
            // Aquí simularíamos la lógica que en el futuro llamará a sp_QSNDDTAQ2.
            // Por ahora, usamos 'async/await' para simular que es un proceso asíncrono que toma unos milisegundos.
            await Task.Delay(50); 

            // Generamos el identificador transaccional único real desde la lógica de negocio
            string procesoId = Guid.NewGuid().ToString();

            return procesoId;
        }
    }
}
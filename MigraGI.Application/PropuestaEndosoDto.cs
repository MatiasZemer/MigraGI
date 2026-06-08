using System.Collections.Generic;
using System.ComponentModel.DataAnnotations; // REGLA CLAVE: Habilita los decoradores de validación
using MigraGI.Domain;

namespace MigraGI.Application
{
    /// <summary>
    /// Layout general de la propuesta de endoso con validación de rango nativa.
    /// </summary>
    public class PropuestaEndosoDto
    {
        public string NumeroPropuesta { get; set; } = string.Empty;
        
        // Este decorador obliga a .NET a validar que el número enviado esté definido dentro de TipoEndoso (10, 31, 71, 72)
        [EnumDataType(typeof(TipoEndoso), ErrorMessage = "El tipo de endoso provisto no es válido para el sistema.")]
        public TipoEndoso TipoEndoso { get; set; }
        
        public string Agente { get; set; } = string.Empty;
        public List<ConceptoEndosoDto> Conceptos { get; set; } = new List<ConceptoEndosoDto>();
    }
}
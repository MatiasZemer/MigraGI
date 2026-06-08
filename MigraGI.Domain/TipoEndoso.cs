namespace MigraGI.Domain
{
    /// <summary>
    /// Define de manera estricta los únicos tipos de endosos generales 
    /// autorizados y soportados por el core transaccional COBOL de MIGRA GI.
    /// </summary>
    public enum TipoEndoso
    {
        // Asignamos explícitamente el valor numérico que espera el Mainframe
        CambioTitular = 10,
        ModificacionCapital = 31,
        InclusionItem = 71,
        ExclusionItem = 72
    }
}
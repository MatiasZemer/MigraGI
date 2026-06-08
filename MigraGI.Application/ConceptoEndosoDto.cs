namespace MigraGI.Application
{
    /// <summary>
    /// Representa un concepto económico o técnico asociado al endoso.
    /// Es el equivalente a los campos individuales dentro de tu OCCURS.
    /// </summary>
    public class ConceptoEndosoDto
    {
        // En COBOL: COD-CONCEPTO PIC X(04).
        public string CodigoConcepto { get; set; } = string.Empty;

        // En COBOL: VALOR-CONCEPTO PIC 9(08)V99. 
        // Usamos 'decimal' en C# porque es el tipo que garantiza precisión matemática para dinero (actuarial).
        public decimal Valor { get; set; }

        // En COBOL: DESCRIPCION PIC X(30).
        public string Descripcion { get; set; } = string.Empty;
    }
}
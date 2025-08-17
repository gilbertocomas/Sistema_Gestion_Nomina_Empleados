namespace Sistema_Gestion_Nomina.Entidades
{
    public abstract class Empleado
    {
        public int Id { get; set; }
        public string? Nombre { get; set; }
        public decimal SalarioBase { get; set; }

        public abstract decimal CalcularPago();

        public override string ToString()
        {
            return $"Empleado: {Nombre}, Salario Base: {SalarioBase:C}";
        }
    }
}

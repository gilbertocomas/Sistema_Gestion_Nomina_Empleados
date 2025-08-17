namespace Sistema_Gestion_Nomina.Entidades
{
    public sealed class EmpleadoAsalariado : Empleado
    {
        public decimal SalarioFijo { get; set; }
        public override decimal CalcularPago()
        {
            return SalarioFijo;
        }
    }
}

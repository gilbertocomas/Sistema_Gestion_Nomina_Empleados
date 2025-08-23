using Sistema_Gestion_Nomina.Interfaces;

namespace Sistema_Gestion_Nomina.Entidades
{
    public sealed class EmpleadoAsalariado : Empleado, ICalcularPago
    {
        public decimal SalarioFijo { get; set; }
        public decimal CalcularPago()
        {
            return SalarioFijo;
        }
    }
}

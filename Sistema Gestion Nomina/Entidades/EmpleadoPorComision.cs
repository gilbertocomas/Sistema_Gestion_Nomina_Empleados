using Sistema_Gestion_Nomina.Interfaces;

namespace Sistema_Gestion_Nomina.Entidades
{
    public class EmpleadoPorComision : Empleado, ICalcularPago
    {
        public decimal Ventas { get; set; }
        public decimal PorcentajeComision { get; set; }
        public virtual decimal CalcularPago()
        {
            return Ventas * PorcentajeComision / 100;
        }
    }
}

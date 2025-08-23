using Sistema_Gestion_Nomina.Interfaces;

namespace Sistema_Gestion_Nomina.Entidades
{
    public sealed class EmpleadoPorHora : Empleado, ICalcularPago
    {
        public double HorasTrabajadas { get; set; }
        public decimal TarifaHora { get; set; }
        public decimal CalcularPago()
        {
            if(HorasTrabajadas < 0 || TarifaHora < 0)
                throw new ArgumentException("Las horas trabajadas y la tarifa por hora deben ser mayores o iguales a cero.");

            if(HorasTrabajadas <= 40)
            {
                return (decimal) HorasTrabajadas * TarifaHora;
            } else
            {
                return (40 * TarifaHora) + (((decimal) HorasTrabajadas - 40) * TarifaHora * 1.5m);
            }

        }
    }
}

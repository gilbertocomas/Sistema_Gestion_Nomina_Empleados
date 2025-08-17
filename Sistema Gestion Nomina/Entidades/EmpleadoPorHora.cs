namespace Sistema_Gestion_Nomina.Entidades
{
    public sealed class EmpleadoPorHora : Empleado
    {
        public double HorasTrabajadas { get; set; }
        public decimal TarifaHora { get; set; }
        public override decimal CalcularPago()
        {
            if(HorasTrabajadas < 0 || TarifaHora < 0)
                throw new ArgumentException("Las horas trabajadas y la tarifa por hora deben ser mayores o iguales a cero.");

            if(HorasTrabajadas <= 40)
            {
                Console.WriteLine($"{HorasTrabajadas} HRs * RD${TarifaHora}");
                return (decimal) HorasTrabajadas * TarifaHora;
            } else
            {
                Console.WriteLine($"Salario = (40 Hrs * RD${TarifaHora}) + ({HorasTrabajadas - 40} Hrs Extras * RD${TarifaHora} * {1.5m})");
                return (40 * TarifaHora) + (((decimal) HorasTrabajadas - 40) * TarifaHora * 1.5m);
            }

        }
    }
}

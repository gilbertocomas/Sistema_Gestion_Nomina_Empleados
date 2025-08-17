namespace Sistema_Gestion_Nomina.Entidades
{
    public class EmpleadoPorComision : Empleado
    {
        public decimal Ventas { get; set; }
        public decimal PorcentajeComision { get; set; }
        public override decimal CalcularPago()
        {
            Console.WriteLine($"Salario = {Ventas} * {PorcentajeComision} / 100;");
            return Ventas * PorcentajeComision / 100;
        }
    }
}

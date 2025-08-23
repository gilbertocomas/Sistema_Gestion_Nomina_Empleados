namespace Sistema_Gestion_Nomina.Entidades
{
    public sealed class EmpleadoAsalariadoComision : EmpleadoPorComision
    {
        public decimal PorcentajeBonificacion { get; set; } = 0.10m;
        public override decimal CalcularPago()
        {
            var comision = base.CalcularPago();
            var bonificacion = SalarioBase * PorcentajeBonificacion;
            return SalarioBase + bonificacion + comision;
        }
    }
}

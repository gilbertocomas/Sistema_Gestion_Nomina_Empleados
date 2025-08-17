using Sistema_Gestion_Nomina.Entidades;

//Caso de uno de los empleados por salario fijo 
EmpleadoAsalariado empleadoPorSalarioFijo = new EmpleadoAsalariado
{
    Nombre = "Carlos Gomez",
    SalarioFijo = 50000.0m
};

//Caso de uno de los empleados por hora con y sin horas extras
EmpleadoPorHora empleadoPorHoraSinHorasExtras = new EmpleadoPorHora
{
    Nombre = "Juan Perez",
    HorasTrabajadas = 39.5,
    TarifaHora = 200.0m
};

EmpleadoPorHora empleadoPorHoraConHorasExtras = new EmpleadoPorHora
{
    Nombre = "Juan Lopez",
    HorasTrabajadas = 46.5,
    TarifaHora = 200.0m
};

//Caso de uno de los empleados por comision
EmpleadoPorComision empleadoPorComision = new EmpleadoPorComision
{
    Nombre = "Maria Lopez",
    Ventas = 100000.0m,
    PorcentajeComision = 10.0m
};

//Caso de uno de los empleados por comision con sueldo base
EmpleadoAsalariadoComision empleadoAsalariadoComision = new EmpleadoAsalariadoComision
{
    Nombre = "Ana Torres",
    Ventas = 150000.0m,
    PorcentajeComision = 10.0m,
    SalarioBase = 30000.0m
};

//Imprimir los resultados de cada empleado
Console.WriteLine($"Empleado: {empleadoPorSalarioFijo.Nombre}, Pago: RD${empleadoPorSalarioFijo.CalcularPago()}");
Console.WriteLine($"Empleado: {empleadoPorHoraSinHorasExtras.Nombre}, Pago: RD${empleadoPorHoraSinHorasExtras.CalcularPago()}");
Console.WriteLine($"Empleado: {empleadoPorHoraConHorasExtras.Nombre}, Pago: RD${empleadoPorHoraConHorasExtras.CalcularPago()}");
Console.WriteLine($"Empleado: {empleadoPorComision.Nombre}, Pago: RD${empleadoPorComision.CalcularPago()}");
Console.WriteLine($"Empleado: {empleadoAsalariadoComision.Nombre}, Pago: RD${empleadoAsalariadoComision.CalcularPago()}");






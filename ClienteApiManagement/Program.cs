using ClienteApiManagement.Services;

Console.WriteLine("Testing api manager");
ServiceManagement service = new ServiceManagement();
string empleados = await service.GetEmpleadosAsync();
Console.WriteLine("----------------------EMPLEADOS----------------------");
Console.WriteLine(empleados);
Console.WriteLine("----------------------FIN EMPLEADOS----------------------");


string departamentos = await service.GetDepartamentosAsync();
Console.WriteLine("----------------------DEPARTAMENTOS----------------------");
Console.WriteLine(departamentos);
Console.WriteLine("----------------------FIN DEPARTAMENTOS----------------------");
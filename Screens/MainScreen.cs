using GymApp.Models;
using GymApp.Services;

namespace GymApp.Screens;

class MainScreen
{
    private bool running = true;
    private readonly MiembroService _service;

    public MainScreen(MiembroService service)
    {
        _service = service;
    }

    public void Show()
    {
        while (running)
        {
            Console.WriteLine("\nBienvenido al Sistema GymApp");
            Console.WriteLine("1. Listar miembros");
            Console.WriteLine("2. Registrar miembro");
            Console.WriteLine("3. Buscar miembro por cédula");
            Console.WriteLine("4. Actualizar teléfono");
            Console.WriteLine("5. Eliminar miembro");
            Console.WriteLine("0. Salir");

            Console.Write("Seleccione una opción: ");
            string opcion = Console.ReadLine()!;

            switch (opcion)
            {
                case "1":
                    foreach (var miembro in _service.SelectAll())
                    {
                        Console.WriteLine($"{miembro.Id} - {miembro.NombreCompleto} - {miembro.Cedula} - {miembro.Telefono}");
                    }
                    break;

                case "2":
                    Console.Write("Nombre completo: ");
                    var nombre = Console.ReadLine()!;

                    Console.Write("Cédula: ");
                    var cedula = Console.ReadLine()!;

                    Console.Write("Teléfono: ");
                    var telefono = Console.ReadLine()!;

                    _service.Insert(nombre, cedula, telefono);
                    Console.WriteLine("Miembro registrado exitosamente");
                    break;

                case "3":
                    Console.Write("Ingrese la cédula: ");
                    var cedulaBuscar = Console.ReadLine()!;

                    var miembroEncontrado = _service.GetByCedula(cedulaBuscar);

                    if (miembroEncontrado != null)
                    {
                        Console.WriteLine($"Nombre: {miembroEncontrado.NombreCompleto}");
                        Console.WriteLine($"Teléfono: {miembroEncontrado.Telefono}");
                    }
                    else
                    {
                        Console.WriteLine("Miembro no encontrado");
                    }
                    break;

                case "4":
                    Console.Write("Cédula del miembro: ");
                    var cedulaActualizar = Console.ReadLine()!;

                    Console.Write("Nuevo teléfono: ");
                    var nuevoTelefono = Console.ReadLine()!;

                    _service.UpdateTelefono(nuevoTelefono, cedulaActualizar);
                    Console.WriteLine("Teléfono actualizado");
                    break;

                case "5":
                    Console.Write("Cédula del miembro a eliminar: ");
                    var cedulaEliminar = Console.ReadLine()!;

                    _service.Delete(cedulaEliminar);
                    Console.WriteLine("Miembro eliminado");
                    break;

                case "0":
                    running = false;
                    break;

                default:
                    Console.WriteLine("Opción no válida");
                    break;
            }
        }
    }
}
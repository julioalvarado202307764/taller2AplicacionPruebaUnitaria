using System;
using RegistroUsuariosConsola.Logica;

class Program
{
    static void Main()
    {
        UsuarioService servicio = new UsuarioService();

        while (true)
        {
            Console.Clear();
            Console.WriteLine("///--- REGISTRO DE USUARIOS ---///");
            Console.Write("Nombre de usuario: ");
            string nombre = Console.ReadLine();

            Console.Write("Correo: ");
            string correo = Console.ReadLine();

            Console.Write("Contraseña: ");
            string contra = Console.ReadLine();

            bool resultado = servicio.RegistrarUsuario(nombre, correo, contra, out string mensaje);

            if (resultado)
            {
                Console.WriteLine("Usuario registrado con éxito.");
            }
            else
            {
                Console.WriteLine($"Error: {mensaje}");
            }

            Console.Write("\n¿Deseas registrar otro usuario? (s/n): ");
            string seguir = Console.ReadLine().ToLower();

            if (seguir != "s")
            {
                break;
            }
        }

        servicio.ListarUsuarios();

        Console.WriteLine("\nPresiona una tecla para salir...");
        Console.ReadKey();
    }
}

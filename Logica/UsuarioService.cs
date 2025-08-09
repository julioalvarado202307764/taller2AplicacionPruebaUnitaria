using System;
using System.Collections.Generic;

namespace RegistroUsuariosConsola.Logica
{
    public class Usuario
    {
        public string NombreUsuario { get; set; }
        public string Correo { get; set; }
        public string Contraseña { get; set; }
    }

    public class UsuarioService
    {
        private List<Usuario> usuariosRegistrados = new List<Usuario>();

        public bool RegistrarUsuario(string nombreUsuario, string correo, string contraseña, out string mensajeError)
        {
            mensajeError = "";

            if (string.IsNullOrWhiteSpace(nombreUsuario))
            {
                mensajeError = "El nombre de usuario es obligatorio.";
                return false;
            }

            if (contraseña.Length < 6)
            {
                mensajeError = "La contraseña debe tener al menos 6 caracteres.";
                return false;
            }

            if (!correo.Contains("@"))
            {
                mensajeError = "El correo no es válido.";
                return false;
            }

            if (usuariosRegistrados.Exists(u => u.NombreUsuario == nombreUsuario))
            {
                mensajeError = "El nombre de usuario ya existe.";
                return false;
            }

            usuariosRegistrados.Add(new Usuario
            {
                NombreUsuario = nombreUsuario,
                Correo = correo,
                Contraseña = contraseña
            });

            return true;
        }

        public void ListarUsuarios()
        {
            Console.WriteLine("\nUsuarios registrados:");
            foreach (var u in usuariosRegistrados)
            {
                Console.WriteLine($"- {u.NombreUsuario} ({u.Correo})");
            }
        }
    }
}

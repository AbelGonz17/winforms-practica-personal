using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using WindowsFormsApp1.Clases;

namespace WindowsFormsApp1
{
    public class Busco
    {
        public static string BuscaPuestoDeTrabajo(string _posicion, out bool found)
        {
            found = false;
            using (SqlConnection cxn = new SqlConnection(cnn.db))
            {
                cxn.Open();
                string query = "SELECT IDPOSICION FROM POSICIONES WHERE NOMBREDEPOSICION = @A1";
                SqlCommand cmd = new SqlCommand(query, cxn);
                cmd.Parameters.AddWithValue("@A1", _posicion);
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    found = true;
                    return dr["IDPOSICION"].ToString();
                }
            }
            return null;
        }

        public static string BuscaSucursal(string _sucursal, out bool found)
        {
            found = false;
            using (SqlConnection cxn = new SqlConnection(cnn.db))
            {
                cxn.Open();
                string query = "SELECT IDSUCURSAL FROM SUCURSALES WHERE NOMBREDESUCURSAL = @A1";
                SqlCommand cmd = new SqlCommand(query, cxn);
                cmd.Parameters.AddWithValue("@A1", _sucursal);
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    found = true;
                    return dr["IDSUCURSAL"].ToString();
                }
            }
            return null;
        }

        // ==========================================
        // VALIDACIÓN DE FORMATO DE USUARIO
        // ==========================================

        /// <summary>
        /// Valida que el usuario tenga el formato USER seguido de números
        /// </summary>
        public static bool ValidarFormatoUsuario(string usuario)
        {
            // Validar formato: USER seguido de uno o más dígitos
            return Regex.IsMatch(usuario, @"^USER\d+$");
        }

        // ==========================================
        // VALIDACIÓN DE CONTRASEÑA SEGURA
        // ==========================================

        /// <summary>
        /// Valida que la contraseña cumpla con requisitos de seguridad
        /// </summary>
        public static (bool esValida, string mensaje) ValidarContraseñaSegura(string password)
        {
            var requisitos = new StringBuilder();
            requisitos.AppendLine("La contraseña debe cumplir los siguientes requisitos:");
            bool cumpleTodos = true;

            // Longitud mínima de 8 caracteres
            if (password.Length < 8)
            {
                requisitos.AppendLine("✗ Mínimo 8 caracteres");
                cumpleTodos = false;
            }
            else
            {
                requisitos.AppendLine("✓ Mínimo 8 caracteres");
            }

            // Longitud máxima según BD (nvarchar(50))
            if (password.Length > 50)
            {
                requisitos.AppendLine("✗ Máximo 50 caracteres");
                cumpleTodos = false;
            }
            else
            {
                requisitos.AppendLine("✓ Máximo 50 caracteres");
            }

            // Al menos una letra mayúscula
            if (!password.Any(char.IsUpper))
            {
                requisitos.AppendLine("✗ Al menos una letra mayúscula (A-Z)");
                cumpleTodos = false;
            }
            else
            {
                requisitos.AppendLine("✓ Al menos una letra mayúscula");
            }

            // Al menos una letra minúscula
            if (!password.Any(char.IsLower))
            {
                requisitos.AppendLine("✗ Al menos una letra minúscula (a-z)");
                cumpleTodos = false;
            }
            else
            {
                requisitos.AppendLine("✓ Al menos una letra minúscula");
            }

            // Al menos un número
            if (!password.Any(char.IsDigit))
            {
                requisitos.AppendLine("✗ Al menos un número (0-9)");
                cumpleTodos = false;
            }
            else
            {
                requisitos.AppendLine("✓ Al menos un número");
            }

            // Al menos un carácter especial
            string caracteresEspeciales = "!@#$%^&*()_+-=[]{}|;:,.<>?";
            if (!password.Any(c => caracteresEspeciales.Contains(c)))
            {
                requisitos.AppendLine("✗ Al menos un carácter especial (!@#$%^&*()_+-=[]{}|;:,.<>?)");
                cumpleTodos = false;
            }
            else
            {
                requisitos.AppendLine("✓ Al menos un carácter especial");
            }

            if (!cumpleTodos)
            {
                requisitos.AppendLine("\nEjemplo: Password123!");
                return (false, requisitos.ToString());
            }

            return (true, "OK");
        }

        // ==========================================
        // VALIDACIÓN DE CORREO ELECTRÓNICO
        // ==========================================

        /// <summary>
        /// Valida que el correo electrónico tenga un formato válido
        /// </summary>
        public static (bool esValido, string mensaje) ValidarCorreoElectronico(string email)
        {
            // Verificar longitud máxima (según BD: nvarchar(150))
            if (email.Length > 150)
                return (false, "El correo es demasiado largo (máximo 150 caracteres)");

            // Verificar formato básico
            string patron = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
            if (!Regex.IsMatch(email, patron))
                return (false, "El correo no tiene un formato válido.\n\nEjemplo: usuario@dominio.com");

            // Verificar que tenga solo un @
            if (email.Count(c => c == '@') != 1)
                return (false, "El correo debe contener exactamente un símbolo @");

            // Dividir en partes
            string[] partes = email.Split('@');
            string usuario = partes[0];
            string dominio = partes[1];

            // Validar usuario (parte antes del @)
            if (usuario.Length < 1)
                return (false, "La parte antes del @ no puede estar vacía");

            if (usuario.StartsWith(".") || usuario.EndsWith("."))
                return (false, "La parte antes del @ no puede empezar ni terminar con punto");

            if (usuario.Contains(".."))
                return (false, "El correo no puede contener puntos consecutivos (..)");

            // Validar dominio (parte después del @)
            if (!dominio.Contains("."))
                return (false, "El dominio debe contener al menos un punto (ej: gmail.com)");

            if (dominio.StartsWith(".") || dominio.EndsWith("."))
                return (false, "El dominio no puede empezar ni terminar con punto");

            if (dominio.Contains(".."))
                return (false, "El dominio no puede contener puntos consecutivos");

            // Validar extensión del dominio
            string[] partesDominio = dominio.Split('.');
            string extension = partesDominio[partesDominio.Length - 1];

            if (extension.Length < 2)
                return (false, "La extensión del dominio debe tener al menos 2 caracteres (ej: .com, .es)");

            return (true, "OK");
        }

        // ==========================================
        // VALIDACIÓN DE EXISTENCIA DE USUARIO
        // ==========================================

        /// <summary>
        /// Valida si un usuario existe en la base de datos y si está activo
        /// </summary>
        public static (bool existe, bool estaActivo, string mensaje) ValidarUsuarioExiste(string usuario)
        {
            try
            {
                using (SqlConnection cxn = new SqlConnection(cnn.db))
                {
                    cxn.Open();
                    string query = "SELECT ACTIVO FROM USUARIO WHERE USERS = @USUARIO";

                    using (SqlCommand cmd = new SqlCommand(query, cxn))
                    {
                        cmd.Parameters.AddWithValue("@USUARIO", usuario);

                        object resultado = cmd.ExecuteScalar();

                        if (resultado == null)
                            return (false, false, "Usuario no encontrado");

                        int activo = Convert.ToInt32(resultado);

                        if (activo == 0)
                            return (true, false, "Usuario inactivo");

                        return (true, true, "Usuario válido");
                    }
                }
            }
            catch (Exception)
            {
                return (false, false, "Error de conexión");
            }
        }

        // ==========================================
        // VALIDACIÓN DE CREDENCIALES (LOGIN)
        // ==========================================

        /// <summary>
        /// Valida las credenciales de usuario y contraseña
        /// </summary>
        public static (bool esValido, string nombreUsuario) ValidarCredenciales(string usuario, string password)
        {
            try
            {
                using (SqlConnection cxn = new SqlConnection(cnn.db))
                {
                    cxn.Open();
                    string query = @"
SELECT NOMBRE 
FROM USUARIO 
WHERE USERS = @USUARIO 
  AND CLAVE = @PASSWORD 
  AND ACTIVO = 1";

                    using (SqlCommand cmd = new SqlCommand(query, cxn))
                    {
                        cmd.Parameters.AddWithValue("@USUARIO", usuario);
                        cmd.Parameters.AddWithValue("@PASSWORD", password);

                        object resultado = cmd.ExecuteScalar();

                        if (resultado != null)
                        {
                            return (true, resultado.ToString());
                        }

                        return (false, null);
                    }
                }
            }
            catch (Exception)
            {
                return (false, null);
            }
        }          
     }   
}
    

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using PruebaMVC.Models;

namespace PruebaMVC.Controllers
{
    [Authorize]
    public class UsuariosController : Controller
    {

        private readonly string _cadena;

        public UsuariosController(IConfiguration config)
        {
            _cadena = config.GetConnectionString("CadenaSQL")!;
        }

        // --- 1. LISTA DE USUARIOS ---
        public IActionResult Index()
        {
            List<Usuario> lista = new();
            using (SqlConnection con = new(_cadena))
            {
                SqlCommand cmd = new("SELECT Id, Nombre, Email FROM Usuarios", con);
                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new Usuario
                        {
                            Id = (int)dr["Id"],
                            Nombre = dr["Nombre"].ToString()!,
                            Email = dr["Email"].ToString()!
                        });
                    }
                }
            }
            return View(lista);
        }

        // --- 2. REGISTRO (GET) ---
        public IActionResult Registrar() => View();

        // --- 3. REGISTRO (POST) CON HASH ---
        [HttpPost]
        public IActionResult Registrar(Usuario u)
        {
            // Encriptamos la contraseña antes de guardarla
            string passwordHash = BCrypt.Net.BCrypt.HashPassword(u.Password);

            using (SqlConnection con = new(_cadena))
            {
                SqlCommand cmd = new("INSERT INTO Usuarios(Nombre, Email, PasswordHash) VALUES(@nom, @em, @pass)", con);
                cmd.Parameters.AddWithValue("@nom", u.Nombre);
                cmd.Parameters.AddWithValue("@em", u.Email);
                cmd.Parameters.AddWithValue("@pass", passwordHash);
                con.Open();
                cmd.ExecuteNonQuery();
            }
            return RedirectToAction("Index");
        }

        // --- 4. EDITAR (GET) ---
        public IActionResult Editar(int id)
        {
            Usuario u = new();
            using (SqlConnection con = new(_cadena))
            {
                SqlCommand cmd = new("SELECT * FROM Usuarios WHERE Id = @id", con);
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        u.Id = (int)dr["Id"]; u.Nombre = dr["Nombre"].ToString()!; u.Email = dr["Email"].ToString()!;
                    }
                }
            }
            return View(u);
        }

        [HttpPost]
        public IActionResult Editar(Usuario u)
        {
            using (SqlConnection con = new(_cadena))
            {
                SqlCommand cmd = new("UPDATE Usuarios SET Nombre=@nom, Email=@em WHERE Id=@id", con);
                cmd.Parameters.AddWithValue("@nom", u.Nombre);
                cmd.Parameters.AddWithValue("@em", u.Email);
                cmd.Parameters.AddWithValue("@id", u.Id);
                con.Open();
                cmd.ExecuteNonQuery();
            }
            return RedirectToAction("Index");
        }
    }
}
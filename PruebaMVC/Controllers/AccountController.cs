using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;



using PruebaMVC.Models;
using Microsoft.Data.SqlClient;

namespace PruebaMVC.Controllers
{
    public class AccountController : Controller
    {

        public IActionResult Login() {
            return View();
        }

        private readonly string _cadena;

        public AccountController(IConfiguration config)
        {
            _cadena = config.GetConnectionString("CadenaSQL")!;
        }


        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            Usuario usuarioEncontrado = null;

            using (SqlConnection con = new(_cadena))
            {
                SqlCommand cmd = new("SELECT * FROM Usuarios WHERE Email = @em", con);
                cmd.Parameters.AddWithValue("@em", model.Email);
                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        usuarioEncontrado = new Usuario
                        {
                            Nombre = dr["Nombre"].ToString()!, // Importante traer el nombre para mostrarlo
                            Email = dr["Email"].ToString()!,
                            PasswordHash = dr["PasswordHash"].ToString()!
                        };
                    }
                }
            }

            // 1. Validamos si el usuario existe y si la contraseña es correcta
            if (usuarioEncontrado != null && BCrypt.Net.BCrypt.Verify(model.Password, usuarioEncontrado.PasswordHash))
            {
                // 2. CREAMOS LA IDENTIDAD (La "llave")
                var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, usuarioEncontrado.Nombre),
            new Claim(ClaimTypes.Email, usuarioEncontrado.Email),
            new Claim("IdUsuario", usuarioEncontrado.Id.ToString()) // Dato extra por si lo necesitas
        };

                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                // 3. FIRMAMOS E INICIAMOS SESIÓN (Crea la cookie en el navegador)
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
                    new ClaimsPrincipal(claimsIdentity));

                // 4. Redirigimos al Home
                return RedirectToAction("Index", "Home");
            }

            // Si llega aquí, es porque algo falló
            ModelState.AddModelError("", "Correo o contraseña incorrectos");
            return View(model);
        }

        public async Task<ActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme); 
        return RedirectToAction("Login");
        }

        public IActionResult Index()
        {
            return View();
        }


        public IActionResult ProbarConexion()
        {
            try
            {
                using (SqlConnection conexion = new SqlConnection(_cadena))
                {
                    conexion.Open(); // Intento abrir la base de datos
                    return Content("✅ ¡Conexión exitosa! El servidor respondió correctamente.");
                }
            }
            catch (Exception ex)
            {
                // Si algo falla, te mostrará el error exacto aquí
                return Content($"❌ Error al conectar: {ex.Message}");
            }
        }
    }
}

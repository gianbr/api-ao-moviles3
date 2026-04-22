using integradora.Models;

namespace integradora.Services
{
  public class AuthService
  {
    private readonly List<Usuario> _usuarios =
    [
      new Usuario
        {
          Id = 1,
          Username = "admin",
          Password = "1234",
          Rol = Roles.ADMIN
        },
      new Usuario
        {
          Id = 2,
          Username = "user",
          Password = "1234",
          Rol = Roles.USER
        }
    ];

    public Usuario? Login(string username, string password)
    {
      return _usuarios.FirstOrDefault(u =>
          u.Username == username && u.Password == password);
    }
  }
}
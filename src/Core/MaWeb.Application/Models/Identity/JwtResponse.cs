
namespace MaWeb.Application.Models.Identity
{
    public class JwtResponse
    {
        public string Token { get; set; }
        public int ExpiresInMinutes { get; set; }
    }
}

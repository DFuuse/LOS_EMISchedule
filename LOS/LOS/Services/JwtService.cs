using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using LOS.Interfaces;
using LOS.Models;
using Microsoft.IdentityModel.Tokens;

namespace LOS.Services
{
    public class JwtService : IJwtService
    {
        private readonly IConfiguration configuration; //IConfiguration reads values from appsettings

        public JwtService(IConfiguration configuration)
        {
            this.configuration = configuration;
        }

        public string GenerateToken(Customer customer)
        {
            var claims = new List<Claim> //This creates a list of user identity data
            {
                new Claim(ClaimTypes.NameIdentifier, customer.CustomerId.ToString()), //Stores customer id in token
                new Claim(ClaimTypes.Name, customer.FirstName + " " + customer.LastName), //Stores full name in token
                new Claim(ClaimTypes.Email, customer.Email), //Stores customer email
                new Claim(ClaimTypes.Role, customer.Role) //Stores role
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"])); //This creates security key from your secret key
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken( //This creates the actual JWT object.
                issuer: configuration["Jwt:Issuer"], //Who created this token
                audience: configuration["Jwt:Audience"],  //Who is this token for
                claims: claims,     //Adds user details inside token.
                expires: DateTime.Now.AddHours(2),  //Token expires after 2 hours.
                signingCredentials: credentials  //Adds digital signature to token.
            );

            return new JwtSecurityTokenHandler().WriteToken(token);  //converts JWT object into string.
        }
    }
}
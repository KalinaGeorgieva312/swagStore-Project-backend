using System.Collections.Generic;
using System.Text.Json;
using System.IO;
using swagStore.Business;
using swagStore.Business.Properties;
using Microsoft.AspNetCore.Mvc;
using SwagStore.Core;

namespace SwagStore.Api.Controllers
{
    [ApiController]
    [Route("/api/admin")]
    public class AdminController : ControllerBase
    {
        [HttpPost("changeProduct")]
        public IActionResult ChangeProduct([FromBody] Product product)
        {
            List<Product> products = JsonFiles.ProductDeserializer();
            var targetProduct = products.FirstOrDefault(x => x.Index == product.Index);
            if (targetProduct == null)
            {
                return BadRequest("Produkt nicht gefunden.");
            }
            else
            {
                List<Brands> brandsList = JsonFiles.BrandsDeserializer();
                var targetBrand = brandsList.FirstOrDefault(x => x.Brand == product.Brand);

                if (targetBrand == null)
                {
                    int newId = brandsList.Count + 1;
                    string stringId = "0" + newId.ToString();
                    brandsList.Add(new Brands { Id = stringId, Brand = product.Brand });

                    JsonFiles.BrandsSerializer(brandsList);
                }

                targetBrand = brandsList.FirstOrDefault(x => x.Brand == product.Brand);

                targetProduct.Color = product.Color;
                targetProduct.Brand = targetBrand.Id;
                targetProduct.PriceEuro = product.PriceEuro;
                targetProduct.Type = product.Type;

                JsonFiles.ProductSerializer(products);
                return Ok(targetProduct);
            }
        }

        [HttpPost("addNewProduct")]
        public IActionResult NewProductAddition([FromBody] Product request)
        {
            if (request == null) { return BadRequest("Leere Produkteigenschaften."); }

            List<Product> products = JsonFiles.ProductDeserializer();

            string brand = request.Brand;
            double price = request.PriceEuro;
            string type = request.Type;
            string color = request.Color;
            string index = (products.Count + 1).ToString();

            List<Brands> brandsList = JsonFiles.BrandsDeserializer();
            var targetBrand = brandsList.FirstOrDefault(x => x.Brand == brand);

            if (targetBrand == null)
            {
                int newId = brandsList.Count + 1;
                string stringId = "0" + newId.ToString();
                brandsList.Add(new Brands { Id = stringId, Brand = brand });

                JsonFiles.BrandsSerializer(brandsList);
            }

            targetBrand = brandsList.FirstOrDefault(x => x.Brand == brand);

            if (price > 0 && brand != string.Empty && type != string.Empty && color != string.Empty)
            {
                Product newProduct = new Product()
                {
                    Index = index,
                    Brand = targetBrand.Id,
                    PriceEuro = price,
                    Type = type,
                    Color = color
                };
                products.Add(newProduct);
                JsonFiles.ProductSerializer(products);
                return Ok();
            }

            return BadRequest("Eine oder mehrere Eigenschaften sind ungültig.");
        }

        [HttpPost("changeUser")]
        public IActionResult ChangeUser([FromBody] ChangedUser user)
        {
            if (user == null) { return BadRequest("Leere Anfrage."); }

            List<User> users = JsonFiles.UserDeserializer();
            var targetUser = users.FirstOrDefault(x => x.Id == user.Id);

            if (targetUser == null)
            {
                return BadRequest("Benutzer nicht gefunden.");
            }
            else
            {
                var hashedPw = Authentication.HashPassword(user.Password);
                bool admin = bool.Parse(user.isAdmin);

                targetUser.UserName = user.Username;
                targetUser.Balance = user.Balance;
                targetUser.IsAdmin = admin;
                targetUser.Hash = hashedPw;

                JsonFiles.UserSerializer(users);
                return Ok(user);
            }
        }

        [HttpPost("addNewUser")]
        public IActionResult NewUserAddition([FromBody] NewUser request)
        {
            if (request == null) { return BadRequest("Leere Anfrage."); }

            string username = request.Username;
            double balance = request.Balance;
            string password = request.Password;
            string isAdmin = request.isAdmin;

            List<User> users = JsonFiles.UserDeserializer();

            bool match = users.Exists(x => x.UserName == username);

            if (!match)
            {
                string hash = Authentication.HashPassword(password);
                bool admin = bool.Parse(isAdmin);
                string userID = (users.Count + 1).ToString();

                User newUser = new User()
                {
                    Id = userID,
                    UserName = username,
                    IsAdmin = admin,
                    Balance = balance,
                    Hash = hash
                };
                users.Add(newUser);
                JsonFiles.UserSerializer(users);

                return Ok(newUser);
            }
            else
            {
                return BadRequest("Ein Benutzer mit diese Name schon existiert!");
            }
        }

    }

    public class ChangedUser
    {
        public string Id { get; set; }
        public string Username { get; set; }
        public double Balance { get; set; }
        public string Password { get; set; }
        public string isAdmin { get; set; }
    }

    public class NewUser
    {
        public string Username { get; set; }
        public double Balance { get; set; }
        public string Password { get; set; }
        public string isAdmin { get; set; }
    }
}

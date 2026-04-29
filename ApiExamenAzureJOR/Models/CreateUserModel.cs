namespace ApiExamenAzureJOR.Models
{
    public class CreateUserModel
    {
        public string Nombre { get; set; }
        public string Email { get; set; }
        public string Pass { get; set; }
        public IFormFile Imagen { get; set; }
    }
}

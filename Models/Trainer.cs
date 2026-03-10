namespace PokemonApi.Models
{
    public class Trainer
    {
        public int Id { get; set; }
        public string? Username { get; set; }
        public string? PasswordHash { get; set; }
    }
}
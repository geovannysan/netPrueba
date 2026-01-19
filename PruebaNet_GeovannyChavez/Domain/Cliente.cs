namespace Domain.Entity
{
    public class Cliente
    {
        public int Id { get; set; } 

       
        public int? UserId { get; set; }

        public string Nombre { get; set; }
        public string Apellido { get; set; }

        public string Documento { get; set; }   
        public string Telefono { get; set; }
        public string Email { get; set; }

        public bool Activo { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}

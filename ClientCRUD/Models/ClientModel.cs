using System.ComponentModel.DataAnnotations;

namespace ClientCRUD.Models
{
    public class ClientModel
    {
        [Key]
        public int ClientID { get; set; }
        public string ClientName { get; set; }
        public string Email { get; set; }
        public DateTime DateRegistered { get; set; }

    }
}

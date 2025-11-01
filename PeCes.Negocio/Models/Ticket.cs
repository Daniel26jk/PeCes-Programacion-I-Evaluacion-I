using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace PeCes.Negocio.Models
{
    public class Ticket
    {
        public string Id { get; set; }           // se asigna en UI o en Create()
        public Cliente Cliente { get; set; }
        public string Producto { get; set; }
        public string Descripcion { get; set; }
        public string Estado { get; set; }
        private DateTime _createdAt = DateTime.Now;
        public DateTime CreatedAt() => _createdAt;
    }
}

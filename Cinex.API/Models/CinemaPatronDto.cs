using Cinex.Core.Entities;
using System.ComponentModel.DataAnnotations.Schema;

namespace Cinex.API.Models
{
    public class CinemaPatronDto
    {
        public int CinemaId { get; set; }
        public int PatronId { get; set; }
        public float Price { get; set; }
        public Patron Patron { get; set; }
        public class PatronDto
        {
            public string Name { get; set; }
        }
    }
}

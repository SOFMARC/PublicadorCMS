using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace Cabesp.Publicador.Domain.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Matricula { get; set; }
        public DateTime Created { get; set; }

        public virtual ICollection<Credential> Credentials { get; set; }
    }
}

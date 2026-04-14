using System;
using System.Collections.Generic;
using System.Text;

namespace Cabesp.Publicador.Domain.Entities
{
    public class Role
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public int? Position { get; set; }
    }
}

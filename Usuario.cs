using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;




namespace ConsoleAppCajero
{
    public class Usuario
    {
        public string Id { get; set; }
        public string Pin { get; set; }
        public string Nombre { get; set; }
        public Cuenta Cuenta { get; set; }

        public Usuario(string id, string pin, string nombre, Cuenta cuenta)
        {
            Id = id;
            Pin = pin;
            Nombre = nombre;
            Cuenta = cuenta;
        }
    }
}
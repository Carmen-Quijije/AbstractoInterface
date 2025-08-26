using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbstractoInterface.Clases
{
    public abstract class Empleado
    {
        public string cedula { get; set; }
        public string nombre { get; set; }
        public Empleado(string cedula,string nombre)
        {
            this.cedula = cedula;
            this.nombre = nombre;
        }

        public abstract decimal calcularSueldo();
        public abstract void imprimir();

    }
}

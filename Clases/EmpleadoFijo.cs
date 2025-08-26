using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbstractoInterface.Clases
{
    public class EmpleadoFijo : Empleado
    {
        public decimal salario { get; set; }
        public override decimal calcularSueldo()
        {
            return salario;
        }
        public EmpleadoFijo(string cedula, string nombre, decimal salario) : base(cedula, nombre)
        {
            this.salario = salario;
        }
       
        public override void imprimir()
        {
            Console.WriteLine($"Empleado Fijo: {nombre}, Cedula: {cedula}, Salario: {salario}");
        }

    }
}

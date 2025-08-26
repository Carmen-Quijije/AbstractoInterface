using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbstractoInterface.Clases
{
    public class EmpleadoComisionQuijije : Empleado
    {
        public decimal totalVentas { get; set; }

        public decimal porcentajeComision { get; set; }

        public override decimal calcularSueldo()
        {
            return totalVentas * porcentajeComision / 100;
        }
        public EmpleadoComisionQuijije(string cedula, string nombre, decimal totalVentas, decimal porcentajeComision) : base(cedula, nombre)
        {
            this.totalVentas = totalVentas;
            this.porcentajeComision = porcentajeComision;

        }

        public override void imprimir()
        {
            Console.WriteLine($"Empleado por Comision: {nombre}, Cedula: {cedula}, Total Ventas: {totalVentas}, Porcentaje Comision: {porcentajeComision}%, Sueldo: {calcularSueldo()}");
        }
    }
}

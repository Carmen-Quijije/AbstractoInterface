using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbstractoInterface.Clases
{
    public class EmpleadoHora:Empleado
    {
        public decimal valorHora { get; set; }
        public int horasTrabajadas { get; set; }
        public override decimal calcularSueldo()
        {
            return valorHora * horasTrabajadas;
        }
        public EmpleadoHora(string cedula, string nombre, decimal valorHora, int horasTrabajadas) : base(cedula, nombre)
        {
            this.valorHora = valorHora;
            this.horasTrabajadas = horasTrabajadas;
        }
        public override void imprimir()
        {
            Console.WriteLine($"Empleado por Hora: {nombre}, Cedula: {cedula}, Valor Hora: {valorHora}, Horas Trabajadas: {horasTrabajadas}, Sueldo: {calcularSueldo()}");
        }
    }
}

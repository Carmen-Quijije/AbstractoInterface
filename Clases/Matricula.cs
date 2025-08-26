using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AbstractoInterface.Interfaces;

namespace AbstractoInterface.Clases
{
    internal class Matricula:IQuijijeCertificado
    {
        public string cedulaEstudiante { get; set; }

        public string nombreEstudiante { get; set; }

        public string curso { get; set; }
        public Matricula(string cedulaEstudiante, string nombreEstudiante, string curso)
        {
            this.cedulaEstudiante = cedulaEstudiante;
            this.nombreEstudiante = nombreEstudiante;
            this.curso = curso;
        }

        public void inscribir()
        {
            Console.WriteLine("Creando certificado de matrícula...");
        }
        public void enviarCertificadoConAdjunto()
        {
            Console.WriteLine("Enviando certificado de matrícula con adjunto...");
        }
        public void enviarCertificadoConCopia()
        {
            Console.WriteLine("Enviando certificado de matrícula con copia...");
        }
        public void enviarCertificadoConCopiaOculta()
        {
            Console.WriteLine("Enviando certificado de matrícula con copia oculta...");
        }

        public void imprimir()
        {
            Console.WriteLine($"Matricula Estudiante: {nombreEstudiante}, Cedula: {cedulaEstudiante}, Materia: {curso}");
        }
    }
}

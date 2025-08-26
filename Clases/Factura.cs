using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AbstractoInterface.Interfaces;

namespace AbstractoInterface.Clases
{
    public class Factura : IEnvioMail, IImpresion
    {
        public string numero { get; set; }
        public decimal monto { get; set; }
        public Factura(string numero, decimal monto)
        {
            this.numero = numero;
            this.monto = monto;
        }
        public void enviarMail()
        {
            Console.WriteLine($"Enviando factura {numero} por mail.");
        }
        public void enviarMailConCopia()
        {
            Console.WriteLine($"Enviando factura {numero} por mail con copia.");
        }
        public void enviarMailConCopiaOculta()
        {
            Console.WriteLine($"Enviando factura {numero} por mail con copia oculta.");
        }
        public void enviarMailConAdjunto()
        {
            Console.WriteLine($"Enviando factura {numero} por mail con adjunto.");
        }
        public void imprimir()
        {
            Console.WriteLine($"Factura Numero: {numero}, Monto: {monto}");
        }
        public void imprimirImpresora()
        {
            Console.WriteLine($"Imprimiendo factura {numero} en impresora.");
        }
        public void imprimirPdf()
        {
            Console.WriteLine($"Imprimiendo factura {numero} en PDF.");
        }

        public void exportarExcel()
        {
            Console.WriteLine($"Exportando factura {numero} como Excel.");
        }

    }
}

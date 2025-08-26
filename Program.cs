// See https://aka.ms/new-console-template for more information
using AbstractoInterface.Clases;


EmpleadoFijo empFijo = new EmpleadoFijo("1234567890", "Juan Perez", 1500.00m);
empFijo.imprimir();
EmpleadoHora empHora = new EmpleadoHora("0987654321", "Maria Gomez", 20.00m, 80);
empHora.imprimir();
EmpleadoComisionQuijije empComision = new EmpleadoComisionQuijije("0929174456", "Carmen Quijije", 8000.00m, 20);
empComision.imprimir();
Factura factura1 = new Factura("F001", 250.75m);
factura1.imprimir();
factura1.enviarMail();
factura1.imprimirImpresora();
factura1.imprimirPdf();
factura1.exportarExcel();
Matricula matricula1 = new Matricula("0929174456", "Emily Cedillo", "Matemática");
matricula1.inscribir();
matricula1.enviarCertificadoConAdjunto();
matricula1.enviarCertificadoConCopia();
matricula1.imprimir();
Console.ReadLine();

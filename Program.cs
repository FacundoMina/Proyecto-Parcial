using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClassLibrary5;

namespace Proyecto_Parcial
{
    internal class Program
    {
        static void Main(string[] args)
        {   
            List<Libro> LibroFisico = new List<Libro>();
            List<Libro> LibroVirtual = new List<Libro>();
            List<Libro> ISBNRegistrados = new List<Libro>();
           

            bool continuar = true; // esta variable iniciada en true es para que cuando cambie a false el programa se cierre

            while (continuar)
            {
                Console.Clear();
                Console.WriteLine("=== MENÚ PRINCIPAL ===");
                Console.WriteLine("1. ");
                Console.WriteLine("2. ");
                Console.WriteLine("3. ");
                Console.WriteLine("4. Salir ");
                Console.Write("Seleccione una opción: ");

                string opcion = Console.ReadLine();

                Console.Clear();

                switch (opcion)
                {
                    case "1":

                        Console.WriteLine("Registrar un Libro.");

                        Console.Write("Elija si el Libro sera fisico o virtual:");
                        string Tipo = Console.ReadLine().ToLower();
                        switch (Tipo)
                        {

                            case "fisico":
                                Console.Write("Ingrese el título del libro: ");
                                string titulo = Console.ReadLine();
                                Console.Write("Ingrese el autor del libro: ");
                                string autor = Console.ReadLine();
                                Console.Write("Ingrese el ISBN del libro: ");
                                string isbn = Console.ReadLine();

                                bool isbnExiste = false;
                                foreach (var libro in ISBNRegistrados) /* recorre la lista de libros para determinar si el isbn ya esta registrado o existe*/
                                {
                                    if (libro.ISBN == isbn)
                                    {
                                        isbnExiste = true;
                                        break;
                                    }
                                }
                                if (isbnExiste)
                                {
                                    Console.WriteLine("El ISBN ya está registrado. No se puede registrar el libro.");
                                }
                                else
                                {
                                    Libro libroNuevo = new Libro(titulo, autor, isbn);
                                    LibroFisico.Add(libroNuevo);
                                    ISBNRegistrados.Add(libroNuevo);
                                    Console.WriteLine("Libro físico registrado exitosamente.");
                                }
                                break;
                               




                            case "virtual":

                                Console.Write("Ingrese el título del libro: ");
                                string tituloV = Console.ReadLine();
                                Console.Write("Ingrese el autor del libro: ");
                                string autorV = Console.ReadLine();
                                Console.Write("Ingrese el ISBN del libro: ");
                                string isbnV = Console.ReadLine();
                                Libro libroV = new Libro(tituloV, autorV, isbnV);
                                LibroVirtual.Add(libroV);
                                Console.WriteLine("Libro virtual registrado exitosamente.");
                                break;
                        }
                    case "2":
                        Console.WriteLine("Registrar Prestamo:");
                        Console.WriteLine("Ingrese el ISBN del libro a prestar:");
                        string isbnPrestamo = Console.ReadLine();
                       
                        
                        break;



                    case "3":
                        Console.WriteLine("Informacion Libros:");
                        Console.WriteLine("Ingresar ISBN:");
                         string isbnInfo = Console.ReadLine();
                                foreach (var libro in ISBNRegistrados) //recorre la lista de libros para encontrar el libro deseado y devuelve la informacion (o almenos eso deberia hacer)
                                {
                                    if (libro.ISBN == isbnInfo)
                                    {
                                        Console.WriteLine($"Título: {libro.Titulo}");
                                        Console.WriteLine($"Autor: {libro.Autor}");
                                        Console.WriteLine($"ISBN: {libro.ISBN}");
                                        Console.WriteLine($"Veces Prestado: {libro.Prestado()}");
                                        break;
                                    }
                                    else
                                    {
                                        Console.WriteLine("El ISBN no está registrado.");
                                        break;
                                    }
                                }
                                break;
                    case "4":
                        Console.WriteLine("Mostrar todos los libros y estadisticas generales:");
                                int TotalLibrosF = 0;
                                foreach (var libro in LibroFisico)//recorre la lista de libros fisicos sumandolos y mostrando su informacion
                                {
                                    TotalLibrosF++;
                                    Console.WriteLine($"Título: {libro.Titulo}, Autor: {libro.Autor}, ISBN: {libro.ISBN}");
                                }
                                Console.WriteLine($"Total de libros físicos: {TotalLibrosF}");
                        int TotalLibrosV = 0;
                                foreach (var libro in LibroVirtual)//recorre la lista de libros virtuales sumandolos y mostrando su informacion
                        {
                                    TotalLibrosV++;
                                    Console.WriteLine($"Título: {libro.Titulo}, Autor: {libro.Autor}, ISBN: {libro.ISBN}");
                                }
                                Console.WriteLine($"Total de libros virtuales: {TotalLibrosV}");
                        break;         

                    case "5":
                        Console.WriteLine("Salir del programa");

                    

                   
                        continuar = false;
                        break;

                    default:
                        Console.WriteLine("La opcion que selecciono no pertenece a ninguno de los casos.");
                        break;
                }

                if (continuar)
                {
                    Console.WriteLine("\nPresione una tecla para volver al menú...");
                    Console.ReadKey();
                }
            }

        } 
    }
    
}

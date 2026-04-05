using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Práctica1
{
    public class Opciones
    {
        public static Alumno cabecera = null;
        public static Random rnd = new Random();

        public static void RegistrarAlumno()
        {
            //Usuario
            Alumno nuevo = new Alumno();
            Console.WriteLine(" Ingrese Nombres y Apellidos: ");
            nuevo.Nombres = Console.ReadLine();

            //Edad
            Console.WriteLine(" Ingrese Edad: ");
            nuevo.Edad = int.Parse(Console.ReadLine());

            //Código
            nuevo.Codigo = "N" + rnd.Next(1000, 10000) + "P";

            //Correo
            string[] partes = nuevo.Nombres.ToLower().Split(' ');
            string correo = partes[0];
            for (int i = 1; i < partes.Length; i++)
            {
                correo += partes[i][0];
            }
            nuevo.Correo = correo + "@upn.pe";

            //Notas
            for (int i = 0; i < 2; i++)
            {
                Console.WriteLine($"Nombre del curso: {i + 1}: ");
                nuevo.Notas[i, 0] = Console.ReadLine();
                Console.WriteLine(" Nota 1: ");
                nuevo.Notas[i, 1] = Console.ReadLine();
                Console.WriteLine(" Nota 2: ");
                nuevo.Notas[i, 2] = Console.ReadLine();
            }

            //Método de Insertar al Final de una Lista
            if (cabecera == null)
            {
                cabecera = nuevo;
            }
            else
            {
                Alumno temporal = cabecera;
                while (temporal.Siguiente != null)
                {
                    temporal = temporal.Siguiente;
                }
                temporal.Siguiente = nuevo;
            }
            Console.WriteLine(" Alumno registrado con éxito!!!!");

        }
        public static void MostrarLista()
        {
            Alumno temporal = cabecera;
            while (temporal != null)
            {
                Console.WriteLine($" \nCodigo: {temporal.Codigo} | Nombre: {temporal.Nombres} | Edad: {temporal.Edad} | Correo: {temporal.Correo}");
                Console.WriteLine(" Curso\t\tN1\tN2");
                for (int i = 0; i < 2; i++)
                {
                    Console.WriteLine($"{temporal.Notas[i, 0]}\t{temporal.Notas[i, 1]}\t{temporal.Notas[i, 2]}");
                }
                temporal = temporal.Siguiente;
            }
        }
        public static void ContarAlumnos()
        {
            int contador = 0;
            Alumno temporal = cabecera;
            while (temporal != null)
            {
                contador++;
                temporal = temporal.Siguiente;
            }
            Console.WriteLine($" Total de alumnos registrados: {contador}");
        }
        public static void BuscarAlumno()
        {
            if (cabecera == null)
            {
                Console.WriteLine("No hay alumnos registrados");
                return;
            }
            Console.WriteLine("Ingrese NOMBRE o CODIGO a buscar");
            string dato = Console.ReadLine().ToLower();

            Alumno temporal = cabecera;
            bool encontrado = false;

            while(temporal != null)
            {
                if (temporal.Nombres.ToLower().Contains(dato) || temporal.Codigo.ToLower()== dato)
                {
                    Console.WriteLine($"\nCodigo: {temporal.Codigo} | Nombre: {temporal.Nombres} | Edad: {temporal.Edad} | Correo: {temporal.Correo}");
                    Console.WriteLine("Curso\t\tN1\tN2");

                    for (int i = 0; i < 2; i++)
                    {
                        Console.WriteLine($"{temporal.Notas[i, 0]}\t{temporal.Notas[i, 1]}\t{temporal.Notas[i, 2]}");
                    }
                    encontrado = true;
                }
                temporal = temporal.Siguiente;
            }
            if (!encontrado)
            {
                Console.WriteLine("Alumno no encontrado");
            }
        }
        public static void OrdenarAlumno()
        {
            if (cabecera == null)
            {
                Console.WriteLine("No hay Alumnos para ordenar");
                return;
            }
            Alumno actual = cabecera;

            while (actual != null)
            {
                Alumno siguiente = actual.Siguiente;

                while (siguiente != null)
                {
                    if (string.Compare(actual.Nombres, siguiente.Nombres) > 0)
                    {
                        // ME AYUDO LA IA - NO SABIA QUE HACER XDDD, OJALA NO ME TOQUE ESTA PARTE NI YO LO SE JSJSJS
                        // INTERCAMBIO DE DATOS
                        string tempCodigo = actual.Codigo;
                        string tempNombre = actual.Nombres;
                        int tempEdad = actual.Edad;
                        string tempCorreo = actual.Correo;
                        string[,] tempNotas = actual.Notas;

                        actual.Codigo = siguiente.Codigo;
                        actual.Nombres = siguiente.Nombres;
                        actual.Edad = siguiente.Edad;
                        actual.Correo = siguiente.Correo;
                        actual.Notas = siguiente.Notas;

                        siguiente.Codigo = tempCodigo;
                        siguiente.Nombres = tempNombre;
                        siguiente.Edad = tempEdad;
                        siguiente.Correo = tempCorreo;
                        siguiente.Notas = tempNotas;
                    }
                    siguiente = siguiente.Siguiente;
                }
                actual = actual.Siguiente;
            }
            Console.WriteLine("Lista ordenada correctamente.");
        }
        public static void BusquedaInterpolacion ()
        {
            if (cabecera == null)
            {
                Console.WriteLine("LISTA VACIA");
                return;
            }
            Console.Write("Ingrese código numérico: ");
            int valor = int.Parse(Console.ReadLine());

            // Contar nodos
            int longitud = 0;
            Alumno temp = cabecera;
            while (temp != null)
            {
                longitud++;
                temp = temp.Siguiente;
            }
            // Pasar el arreglo
            Alumno[] arreglo = new Alumno[longitud];
            temp = cabecera;
            for (int i = 0; i < longitud; i++)
            {
                arreglo[i] = temp;
                temp = temp.Siguiente;
            }
            int bajo  = 0, alto = longitud -1;
            while (bajo <= alto)
            {
                int valBajo = int.Parse(arreglo[bajo].Codigo.Substring(1, 4));
                int valAlto = int.Parse(arreglo[alto].Codigo.Substring(1, 4));
                if (valAlto == valBajo) break;
                int pos = bajo + ((valor - valBajo) * (alto - bajo)) / (valAlto - valBajo);
                int actual = int.Parse(arreglo[pos].Codigo.Substring(1, 4));

                if (actual == valor)
                {
                    Console.WriteLine("ENCONTRADO");
                    Console.WriteLine(arreglo[pos].Nombres);
                    return;
                }
                if (actual < valor)
                    bajo = pos + 1;
                else
                    alto = pos - 1;
                
            }
        }
    }
}
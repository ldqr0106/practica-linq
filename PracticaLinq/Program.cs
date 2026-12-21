using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        string? opcion;
        do
        {
            Console.WriteLine("\n=== PRÁCTICA DE LINQ ===");
            Console.WriteLine("1. Sucursales con existencias suficientes");
            Console.WriteLine("2. Precios dentro del presupuesto");
            Console.WriteLine("3. Nombres de clientes para un reporte");
            Console.WriteLine("4. Tickets pendientes");
            Console.WriteLine("5. Búsqueda de un código de producto");
            Console.WriteLine("6. Resultados para dos componentes");
            Console.WriteLine("7. Países por código");
            Console.WriteLine("8. Productos y categorías");
            Console.WriteLine("0. Salir");
            Console.Write("Opción: ");
            opcion = Console.ReadLine();
            if (opcion is null) break;

            switch (opcion.Trim())
            {
                case "1": Problema1(); break;
                case "2": Problema2(); break;
                case "3": Problema3(); break;
                case "4": Problema4(); break;
                case "5": Problema5(); break;
                case "6": Problema6(); break;
                case "7": Problema7(); break;
                case "8": Problema8(); break;
                case "0": Console.WriteLine("Hasta luego."); break;
                default: Console.WriteLine("Opción no válida."); break;
            }
        } while (opcion.Trim() != "0");
    }

    static void Mostrar<T>(IEnumerable<T> datos, string mensajeVacio)
    {
        if (!datos.Any())
        {
            Console.WriteLine(mensajeVacio);
            return;
        }
        Console.WriteLine(string.Join(", ", datos));
        Console.WriteLine($"Cantidad: {datos.Count()}");
    }

    static void Problema1()
    {
        List<int> existencias = new List<int> { 85, 60, 70, 95, 70, 40 };
        int cantidadSolicitada = 70;

        foreach (int pedido in new[] { cantidadSolicitada, 100, 40 })
        {
            List<int> suficientes = existencias.Where(e => e >= pedido).ToList();
            Console.WriteLine($"\nPedido de {pedido} unidades:");
            Mostrar(suficientes, "Ninguna sucursal puede atender el pedido.");
        }
    }

    static void Problema2()
    {
        List<decimal> precios = new List<decimal> { 25m, 10m, 40m, 15m, 10m, 30m };
        decimal presupuesto = 25m;

        foreach (decimal limite in new[] { presupuesto, 5m, 40m })
        {
            List<decimal> disponibles = precios.Where(p => p <= limite).OrderBy(p => p).ToList();
            Console.WriteLine($"\nPresupuesto {limite}:");
            Mostrar(disponibles, "No hay precios dentro del presupuesto.");
        }
    }

    static void Problema3()
    {
        List<Cliente> clientes = new List<Cliente>
        {
            new Cliente(101, "Ana"),
            new Cliente(102, "Roberto"),
            new Cliente(103, "Luis"),
            new Cliente(104, "Ana")
        };
        List<Cliente> ampliada = clientes.Append(new Cliente(105, "María José")).ToList();

        var casos = new (string Titulo, List<Cliente> Datos)[]
        {
            ("Caso inicial", clientes),
            ("Con María José", ampliada),
            ("Lista vacía", new List<Cliente>())
        };

        foreach (var caso in casos)
        {
            List<string> nombres = caso.Datos.Select(c => c.Nombre).ToList();
            Console.WriteLine($"\n{caso.Titulo}:");
            Mostrar(nombres, "No hay clientes.");
        }
    }

    static void Problema4()
    {
        List<Ticket> tickets = new List<Ticket>
        {
            new Ticket("Instalar editor", "Pendiente", 1),
            new Ticket("Restablecer red", "Pendiente", 3),
            new Ticket("Revisar impresora", "Cerrado", 3),
            new Ticket("Configurar correo", "Pendiente", 2)
        };
        string estadoBuscado = "Pendiente";

        List<Ticket> ampliada = tickets
            .Append(new Ticket("Recuperar acceso", "Pendiente", 3))
            .Append(new Ticket("Cambiar teclado", "Cerrado", 1))
            .ToList();

        var casos = new (List<Ticket> Datos, string Estado)[]
        {
            (tickets, estadoBuscado),
            (ampliada, estadoBuscado),
            (ampliada, "En proceso")
        };

        foreach (var caso in casos)
        {
            List<string> titulos = caso.Datos
                .Where(t => t.Estado == caso.Estado)
                .OrderByDescending(t => t.Prioridad)
                .Select(t => t.Titulo)
                .ToList();
            Console.WriteLine($"\nEstado \"{caso.Estado}\" ({caso.Datos.Count} tickets en total):");
            Mostrar(titulos, "No hay tickets con ese estado.");
        }
    }

    static void Problema5()
    {
        List<string> codigos = new List<string> { "P-100", "P-200", "P-300", "P-100" };
        string codigoBuscado = "P-100";

        foreach (List<string> fuente in new[] { codigos, new List<string>() })
        {
            foreach (string buscado in new[] { codigoBuscado, "P-999" })
            {
                Console.WriteLine($"\nBuscar {buscado} en {fuente.Count} códigos:");

                // Versión 1: First lanza una excepción si no hay coincidencias
                try
                {
                    string encontrado = fuente.First(c => c == buscado);
                    Console.WriteLine($"Versión 1: {encontrado}");
                }
                catch (InvalidOperationException)
                {
                    Console.WriteLine("Versión 1: el código no existe.");
                }

                // Versión 2: FirstOrDefault devuelve null sin excepción
                string? resultado = fuente.FirstOrDefault(c => c == buscado);
                Console.WriteLine($"Versión 2: {resultado ?? "el código no existe."}");
            }
        }
    }

    static void Problema6()
    {
        List<int> edades = new List<int> { 15, 22, 17, 30, 18 };
        List<int> sinMayores = new List<int> { 10, 15, 17 };

        foreach (List<int> fuente in new[] { edades, sinMayores })
        {
            List<int> lista = fuente.Where(e => e >= 18).ToList();
            int[] arreglo = fuente.Where(e => e >= 18).ToArray();

            Console.WriteLine($"\nFuente: {string.Join(", ", fuente)}");
            Console.Write("Lista: ");
            Mostrar(lista, "sin mayores de edad.");
            Console.Write("Arreglo: ");
            Mostrar(arreglo, "sin mayores de edad.");

            lista.Add(40);
            if (arreglo.Length > 0) arreglo[0] = 23;

            Console.WriteLine("Después de los cambios:");
            Console.Write("Lista: ");
            Mostrar(lista, "vacía.");
            Console.Write("Arreglo: ");
            Mostrar(arreglo, "vacío.");
            Console.WriteLine($"Original: {string.Join(", ", fuente)}");
        }
    }

    static void Problema7()
    {
        List<Pais> paises = new List<Pais>
        {
            new Pais("PA", "Panamá"),
            new Pais("PE", "Perú"),
            new Pais("CL", "Chile")
        };
        Dictionary<string, string> diccionario = paises.ToDictionary(p => p.Codigo, p => p.Nombre);

        foreach (string codigo in new[] { "PA", "MX" })
        {
            if (diccionario.TryGetValue(codigo, out string? nombre))
                Console.WriteLine($"{codigo}: {nombre}");
            else
                Console.WriteLine($"El código {codigo} no existe.");
        }
    }

    static void Problema8()
    {
        List<Categoria> categorias = new List<Categoria>
        {
            new Categoria(1, "Papelería"),
            new Categoria(2, "Tecnología"),
            new Categoria(3, "Hogar")
        };
        List<Producto> productos = new List<Producto>
        {
            new Producto("Cuaderno", 1),
            new Producto("Ratón", 2),
            new Producto("Lápiz", 1),
            new Producto("Artículo especial", 99)
        };
        List<Categoria> con99 = categorias.Append(new Categoria(99, "Especiales")).ToList();
        List<Categoria> conUtiles = con99.Append(new Categoria(1, "Útiles")).ToList();

        var casos = new (string Titulo, List<Categoria> Datos)[]
        {
            ("Caso inicial", categorias),
            ("Con categoría 99", con99),
            ("Con otra categoría 1", conUtiles)
        };

        foreach (var caso in casos)
        {
            List<string> parejas = productos
                .Join(caso.Datos,
                      p => p.CategoriaId,
                      c => c.Id,
                      (p, c) => $"{p.Nombre} - {c.Nombre}")
                .ToList();
            Console.WriteLine($"\n{caso.Titulo}:");
            parejas.ForEach(Console.WriteLine);
            if (!parejas.Any()) Console.WriteLine("No hay coincidencias.");
        }
    }
}

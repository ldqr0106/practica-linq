public class Cliente
{
    public int Id { get; }
    public string Nombre { get; }
    public Cliente(int id, string nombre) { Id = id; Nombre = nombre; }
}

public class Ticket
{
    public string Titulo { get; }
    public string Estado { get; }
    public int Prioridad { get; }
    public Ticket(string titulo, string estado, int prioridad) { Titulo = titulo; Estado = estado; Prioridad = prioridad; }
}

public class Pais
{
    public string Codigo { get; }
    public string Nombre { get; }
    public Pais(string codigo, string nombre) { Codigo = codigo; Nombre = nombre; }
}

public class Categoria
{
    public int Id { get; }
    public string Nombre { get; }
    public Categoria(int id, string nombre) { Id = id; Nombre = nombre; }
}

public class Producto
{
    public string Nombre { get; }
    public int CategoriaId { get; }
    public Producto(string nombre, int categoriaId) { Nombre = nombre; CategoriaId = categoriaId; }
}

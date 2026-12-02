using System.Globalization;
using AccesoDatos;
using AccesoDatos.Entidades;
using Microsoft.EntityFrameworkCore;

using var db = new SegurosDbContext();
db.Database.Migrate();

var cultura = CultureInfo.GetCultureInfo("es-AR");

while (true)
{
    Console.WriteLine("""

        === Compañía de seguros ===
        1. Alta cliente
        2. Alta póliza
        3. Ver pólizas
        4. Mostrar pólizas con mayor monto asegurado
        5. Cantidad total de pólizas
        6. Mostrar pólizas ordenadas por número de póliza
        7. Verificar si existen pólizas registradas
        8. Ver clientes
        0. Salir
        """);

    switch (Leer("Opción: "))
    {
        case "1":
            AltaCliente();
            break;
        case "2":
            AltaPoliza();
            break;
        case "3":
            MostrarPolizas(ConsultarPolizas().OrderBy(poliza => poliza.Id));
            break;
        case "4":
            MostrarPolizasDeMayorMonto();
            break;
        case "5":
            Console.WriteLine($"Cantidad total de pólizas: {db.Polizas.Count()}.");
            break;
        case "6":
            MostrarPolizas(ConsultarPolizas().OrderBy(poliza => poliza.Numero));
            break;
        case "7":
            Console.WriteLine(db.Polizas.Any()
                ? "Hay pólizas registradas."
                : "No hay pólizas registradas.");
            break;
        case "8":
            MostrarClientes();
            break;
        case "0":
        case null:
            return;
        default:
            Console.WriteLine("Opción inválida.");
            break;
    }
}

void AltaCliente()
{
    var nombre = Leer("Nombre: ");
    if (string.IsNullOrWhiteSpace(nombre))
    {
        Console.WriteLine("Ingresá un nombre.");
        return;
    }

    var dni = Leer("DNI (sin puntos): ");
    if (string.IsNullOrEmpty(dni) || !dni.All(char.IsAsciiDigit))
    {
        Console.WriteLine("El DNI debe contener solo dígitos.");
        return;
    }

    dni = dni.TrimStart('0');
    if (dni.Length == 0)
    {
        Console.WriteLine("El DNI debe ser mayor a cero.");
        return;
    }

    if (db.Clientes.Any(cliente => cliente.Dni == dni))
    {
        Console.WriteLine("Ya existe un cliente con ese DNI.");
        return;
    }

    db.Clientes.Add(new Cliente { Nombre = nombre, Dni = dni });
    db.SaveChanges();
    Console.WriteLine("Cliente registrado.");
}

void AltaPoliza()
{
    if (!MostrarClientes())
    {
        return;
    }

    if (!int.TryParse(Leer("ID del cliente: "), out var clienteId)
        || !db.Clientes.Any(cliente => cliente.Id == clienteId))
    {
        Console.WriteLine("El cliente seleccionado no existe.");
        return;
    }

    if (!long.TryParse(Leer("Número de póliza: "), out var numero) || numero <= 0)
    {
        Console.WriteLine("El número de póliza debe ser un entero positivo.");
        return;
    }

    if (db.Polizas.Any(poliza => poliza.Numero == numero))
    {
        Console.WriteLine("Ya existe una póliza con ese número.");
        return;
    }

    var entradaMonto = Leer("Monto asegurado (ej. 150000,50): ");
    const NumberStyles estiloMonto = NumberStyles.AllowDecimalPoint;
    if ((!decimal.TryParse(entradaMonto, estiloMonto, cultura, out var monto)
        && !decimal.TryParse(entradaMonto, estiloMonto, CultureInfo.InvariantCulture, out monto))
        || monto <= 0 || decimal.Round(monto, 2) != monto)
    {
        Console.WriteLine("Ingresá un monto positivo con hasta dos decimales y sin separador de miles.");
        return;
    }

    db.Polizas.Add(new Poliza { Numero = numero, MontoAsegurado = monto, ClienteId = clienteId });
    db.SaveChanges();
    Console.WriteLine("Póliza registrada.");
}

bool MostrarClientes()
{
    var clientes = db.Clientes.AsNoTracking().OrderBy(cliente => cliente.Nombre)
        .ThenBy(cliente => cliente.Id).ToList();

    if (clientes.Count == 0)
    {
        Console.WriteLine("No hay clientes registrados.");
        return false;
    }

    foreach (var cliente in clientes)
    {
        Console.WriteLine($"ID {cliente.Id} | {cliente.Nombre} | DNI {cliente.Dni}");
    }

    return true;
}

IQueryable<Poliza> ConsultarPolizas()
{
    return db.Polizas.AsNoTracking().Include(poliza => poliza.Cliente);
}

void MostrarPolizasDeMayorMonto()
{
    var polizas = ConsultarPolizas().OrderBy(poliza => poliza.Numero).ToList();

    if (polizas.Count == 0)
    {
        MostrarPolizas(polizas);
        return;
    }

    var mayorMonto = polizas.Max(poliza => poliza.MontoAsegurado);
    MostrarPolizas(polizas.Where(poliza => poliza.MontoAsegurado == mayorMonto));
}

void MostrarPolizas(IEnumerable<Poliza> polizas)
{
    var hayPolizas = false;

    foreach (var poliza in polizas)
    {
        hayPolizas = true;
        var monto = poliza.MontoAsegurado.ToString("C2", cultura);
        Console.WriteLine($"Póliza {poliza.Numero} | {monto} | {poliza.Cliente.Nombre} | DNI {poliza.Cliente.Dni}");
    }

    if (!hayPolizas)
    {
        Console.WriteLine("No hay pólizas registradas.");
    }
}

static string? Leer(string mensaje)
{
    Console.Write(mensaje);
    return Console.ReadLine()?.Trim();
}

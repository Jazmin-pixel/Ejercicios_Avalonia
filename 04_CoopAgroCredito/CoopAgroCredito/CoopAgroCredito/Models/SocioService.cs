namespace CoopAgroCredito.Models;

public static class SocioService
{
    private static readonly Dictionary<string, Socio> _socios = new()
    {
        ["CAS-00342"] = new Socio { Codigo = "CAS-00342", NombreCompleto = "Roberto Antonio Ayala García" },
        ["CAS-00101"] = new Socio { Codigo = "CAS-00101", NombreCompleto = "María Guadalupe Hernández" },
        ["CAS-00215"] = new Socio { Codigo = "CAS-00215", NombreCompleto = "José Miguel Flores Ramos" },
        ["CAS-00489"] = new Socio { Codigo = "CAS-00489", NombreCompleto = "Ana Lucía Martínez Cruz" },
        ["CAS-00057"] = new Socio { Codigo = "CAS-00057", NombreCompleto = "Carlos Alberto Mejía Torres" },
    };

    public static Socio? BuscarPorCodigo(string codigo)
    {
        _socios.TryGetValue(codigo.Trim().ToUpper(), out var socio);
        return socio;
    }
}

using System;

namespace FundacionSV.Models;

public class Beneficiario
{
    public string NombreCompleto { get; set; } = string.Empty;
    public string Documento { get; set; } = string.Empty;
    public DateTime? FechaNacimiento { get; set; }
    public string Genero { get; set; } = string.Empty;
    public string OcupacionPrincipal { get; set; } = string.Empty;

    // Dirección
    public string Departamento { get; set; } = string.Empty;
    public string Municipio { get; set; } = string.Empty;
    public string DireccionDetallada { get; set; } = string.Empty;

    // Vulnerabilidad
    public bool EsMadreSolteraJefaHogar { get; set; }
    public bool HogarBajoLineaPobreza { get; set; }
    public bool VictimaViolenciaIntrafamiliar { get; set; }
    public bool PersonaConDiscapacidad { get; set; }
    public bool AdultoMayorSinPension { get; set; }
    public bool PersonaRetornada { get; set; }
    public bool AutorizaDatos { get; set; }

    // Familiares
    public int NumeroPersonasHogar { get; set; }
    public int NumeroHijos { get; set; }
    public string ResponsableEconomico { get; set; } = string.Empty;

    // Necesidades
    public bool NecesitaAlimentacion { get; set; }
    public bool NecesitaEducacion { get; set; }
    public bool NecesitaSaludComunitaria { get; set; }
    public string ObservacionesNecesidades { get; set; } = string.Empty;
}

using System;
using System.Collections.Generic;

namespace AlcaldiaColon.Models;

public enum IncidentType
{
    Bache,
    Alumbrado,
    Basura,
    FugaAgua,
    ArbolCaido,
    Otro
}

public enum SeverityLevel
{
    Leve = 1,
    ModeradoBajo = 2,
    Moderado = 3,
    ModeradoAlto = 4,
    Urgente = 5
}

public class Incident
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public IncidentType Type { get; set; }
    public string Location { get; set; } = string.Empty;
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public SeverityLevel Severity { get; set; } = SeverityLevel.Moderado;
    public List<string> PhotoPaths { get; set; } = new();
    public string ReporterName { get; set; } = string.Empty;
    public string ReporterPhone { get; set; } = string.Empty;
    public bool WantsSmsUpdates { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public string TicketNumber => $"RPT-{CreatedAt:yyyyMMdd}-{Id.ToString()[..4].ToUpper()}";
}

public class IncidentTypeInfo
{
    public IncidentType Type { get; set; }
    public string Label { get; set; } = string.Empty;
    public string Emoji { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public static List<IncidentTypeInfo> All => new()
    {
        new() { Type = IncidentType.Bache,      Label = "Bache en la calle",  Emoji = "🕳️",  Description = "Hoyos o daños en el pavimento" },
        new() { Type = IncidentType.Alumbrado,  Label = "Alumbrado público",  Emoji = "💡",  Description = "Luminarias apagadas o dañadas" },
        new() { Type = IncidentType.Basura,     Label = "Basura acumulada",   Emoji = "🗑️",  Description = "Basura sin recolectar" },
        new() { Type = IncidentType.FugaAgua,   Label = "Fuga de agua",       Emoji = "💧",  Description = "Tuberías rotas o fugas visibles" },
        new() { Type = IncidentType.ArbolCaido, Label = "Árbol caído",        Emoji = "🌳",  Description = "Árbol que obstruye el paso" },
        new() { Type = IncidentType.Otro,       Label = "Otro",               Emoji = "•••", Description = "Otro tipo de incidente" },
    };
}

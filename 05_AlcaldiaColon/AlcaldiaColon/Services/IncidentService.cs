using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using AlcaldiaColon.Models;

namespace AlcaldiaColon.Services;

public class IncidentService
{
    private readonly string _dataPath;
    private readonly List<Incident> _incidents = new();

    public IncidentService()
    {
        _dataPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "AlcaldiaColon", "incidents.json");

        Directory.CreateDirectory(Path.GetDirectoryName(_dataPath)!);
        LoadFromDisk();
    }

    public IReadOnlyList<Incident> GetAll() => _incidents.AsReadOnly();

    public async Task<string> SubmitAsync(Incident incident)
    {
        _incidents.Add(incident);
        await SaveToDiskAsync();
        return incident.TicketNumber;
    }

    private void LoadFromDisk()
    {
        if (!File.Exists(_dataPath)) return;
        try
        {
            var json = File.ReadAllText(_dataPath);
            var loaded = JsonSerializer.Deserialize<List<Incident>>(json);
            if (loaded != null) _incidents.AddRange(loaded);
        }
        catch { /* archivo corrupto — arrancar limpio */ }
    }

    private async Task SaveToDiskAsync()
    {
        var json = JsonSerializer.Serialize(_incidents, new JsonSerializerOptions { WriteIndented = true });
        await File.WriteAllTextAsync(_dataPath, json);
    }
}

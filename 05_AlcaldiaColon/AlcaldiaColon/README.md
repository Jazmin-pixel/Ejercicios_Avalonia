# Alcaldía de Colón — Atención Ciudadana
### Aplicación de escritorio Avalonia UI · C# .NET 8

---

## Requisitos

| Herramienta | Versión mínima |
|---|---|
| .NET SDK | 8.0 |
| Sistema operativo | Windows 10+, Linux, macOS 12+ |

---

## Instalación y ejecución

```bash
# 1. Restaurar paquetes NuGet
dotnet restore

# 2. Ejecutar en modo desarrollo
dotnet run

# 3. Publicar ejecutable autocontenido (Windows)
dotnet publish -c Release -r win-x64 --self-contained true -o ./publish
```

---

## Estructura del proyecto

```
AlcaldiaColon/
├── Models/
│   └── Incident.cs          # Entidades: Incident, IncidentType, SeverityLevel
├── ViewModels/
│   └── MainViewModel.cs     # Lógica MVVM (CommunityToolkit.Mvvm)
├── Views/
│   ├── MainWindow.axaml     # UI principal (formulario + confirmación)
│   └── MainWindow.axaml.cs  # Code-behind mínimo
├── Converters/
│   └── Converters.cs        # BoolToColor, SeverityColor, StepVisibility
├── Services/
│   └── IncidentService.cs   # Persistencia JSON local
├── App.axaml                # Estilos globales y paleta de colores
├── App.axaml.cs             # Composición de dependencias
└── Program.cs               # Punto de entrada
```

---

## Funcionalidades

- ✅ **Selección de tipo** con tarjetas grandes (6 categorías con emoji)
- ✅ **Ubicación** manual o simulación de GPS
- ✅ **Severidad** con slider visual y barras de color dinámicas
- ✅ **Fotos opcionales** (máx. 3, selector de archivos nativo)
- ✅ **Datos de contacto** con validación de campos requeridos
- ✅ **Toggle SMS** para recibir actualizaciones
- ✅ **Pantalla de confirmación** con número de ticket único
- ✅ **Persistencia local** en JSON (~/.local/share/AlcaldiaColon/)

---

## Datos guardados

Los reportes se guardan en:
- **Windows:** `%LOCALAPPDATA%\AlcaldiaColon\incidents.json`
- **Linux/macOS:** `~/.local/share/AlcaldiaColon/incidents.json`

---

## Paleta de colores

| Token | Hex | Uso |
|---|---|---|
| Primary Purple | `#6B3FA0` | Botones, bordes activos, labels |
| Purple Light | `#EDE7F6` | Fondo de tarjetas seleccionadas |
| Accent Green | `#4CAF50` | Severidad baja, confirmación |
| Accent Orange | `#FF9800` | GPS button, severidad media |
| Accent Red | `#F44336` | Severidad urgente, errores |
| Background | `#F8F7FC` | Fondo de página |

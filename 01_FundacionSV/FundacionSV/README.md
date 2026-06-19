# FundaciónSV — Registro de Beneficiarios

Aplicación de escritorio multiplataforma (Windows · Linux · macOS) construida con **Avalonia UI** y **C# .NET 8**.

---

## Requisitos

| Herramienta | Versión mínima |
|---|---|
| .NET SDK | **8.0** |
| Sistema operativo | Linux Mint / Ubuntu 20.04+ / Windows 10+ |

---

## Instalar .NET 8 en Ubuntu / Linux Mint

```bash
# Agregar repositorio de Microsoft
wget https://packages.microsoft.com/config/ubuntu/22.04/packages-microsoft-prod.deb -O packages-microsoft-prod.deb
sudo dpkg -i packages-microsoft-prod.deb
rm packages-microsoft-prod.deb

# Instalar SDK
sudo apt-get update
sudo apt-get install -y dotnet-sdk-8.0
```

Verificar instalación:
```bash
dotnet --version   # debe mostrar 8.x.x
```

---

## Ejecutar la aplicación

```bash
# 1. Clonar o descomprimir el proyecto
cd FundacionSV

# 2. Restaurar paquetes NuGet
dotnet restore

# 3. Ejecutar en modo desarrollo
dotnet run

# 4. (Opcional) Publicar ejecutable único para Linux
dotnet publish -c Release -r linux-x64 --self-contained true -o ./dist
./dist/FundacionSV
```

---

## Estructura del proyecto

```
FundacionSV/
├── Assets/
│   └── AppStyles.axaml         # Estilos globales (colores, botones, inputs)
├── Models/
│   └── Beneficiario.cs         # Modelo de datos del beneficiario
├── ViewModels/
│   └── BeneficiarioViewModel.cs # Lógica del formulario (MVVM)
├── Views/
│   ├── MainWindow.axaml        # UI del formulario completo
│   └── MainWindow.axaml.cs     # Code-behind
├── App.axaml                   # Configuración de la aplicación
├── App.axaml.cs
├── Program.cs                  # Punto de entrada
└── FundacionSV.csproj          # Proyecto .NET
```

---

## Pestañas del formulario

| Pestaña | Contenido |
|---|---|
| **Datos personales** | Nombre, DUI, fecha de nacimiento, género, edad automática, ocupación, dirección, situación de vulnerabilidad |
| **Familiares** | Número de personas en el hogar, hijos, responsable económico |
| **Necesidades** | Programas: Alimentación · Educación · Salud comunitaria |
| **Programas** | Historial de asignaciones (disponible post-registro) |

---

## Campos obligatorios (marcados con *)

- Nombre completo
- Documento (DUI / Carnet de minoridad / Pasaporte)
- Fecha de nacimiento
- Género
- Departamento y Municipio
- Dirección detallada

---

## Tecnologías usadas

- [Avalonia UI 11.1](https://avaloniaui.net/) — Framework UI multiplataforma
- .NET 8 — Runtime
- Patrón MVVM con `INotifyPropertyChanged` nativo
- `ICommand` con `RelayCommand` propio (sin dependencias extras)

---

## Próximos pasos sugeridos

- [ ] Persistencia en SQLite con `Microsoft.Data.Sqlite`
- [ ] Exportar lista de beneficiarios a CSV/Excel
- [ ] Sincronización offline-first con servidor central
- [ ] Foto real del beneficiario con recorte circular

<h1 align="center">Tallazo</h1>

<p align="center"><b><a href="#es">Español</a> · <a href="#en">English</a></b></p>

---

<a id="es"></a>

## Español

Tallazo quiere ser una aplicación para hacer capturas de pantalla en Windows.

> **Prototipo.** Todavía no hace capturas: sirve para explorar el código, no para usarla a diario.

[Qué hay hoy](#es-hoy) · [Qué falta](#es-falta) · [Requisitos y compilación](#es-compilar) · [Código](#es-codigo) · [Créditos y licencia](#es-licencia)

<a id="es-hoy"></a>

### Qué hay hoy

- Una ventana que muestra las resoluciones de las pantallas.
- Una lista con los títulos de las ventanas abiertas, que se pueden copiar al portapapeles.

<a id="es-falta"></a>

### Qué falta

- Hacer la captura de una pantalla, una ventana o una zona.
- Terminar la segunda versión, hecha con WinUI. Contiene código para varios modos de captura, pero no compila.
- Pruebas automáticas y capturas de la aplicación.

<a id="es-compilar"></a>

### Requisitos y compilación

Necesitas Windows y el [SDK de .NET 10](https://dotnet.microsoft.com/download). No hay descargas: se compila desde el código.

```powershell
git clone https://github.com/croketworld/Tallazo.git
cd Tallazo
dotnet build Tallazo/Tallazo/Tallazo.vbproj --configuration Release
```

<a id="es-codigo"></a>

### Código

| Carpeta | Contenido |
| --- | --- |
| `Tallazo/Tallazo` | Ventana actual, en Visual Basic. Compila |
| `Tallazo/Tallazo(winUI)` | Versión con WinUI. No compila |
| `Tallazo/Tallazo(winUI_Package)` | Proyecto para empaquetar la versión con WinUI |

<a id="es-licencia"></a>

### Créditos y licencia

Creado por [CroketWorld](https://croket.tech). Licencia MIT: consulta [LICENSE.txt](LICENSE.txt).

---

<a id="en"></a>

## English

Tallazo aims to be an app for taking screenshots on Windows.

> **Prototype.** It does not take screenshots yet: it is for exploring the code, not for everyday use.

[What there is today](#en-today) · [What is missing](#en-missing) · [Requirements and building](#en-building) · [Code](#en-code) · [Credits and licence](#en-licence)

<a id="en-today"></a>

### What there is today

- A window that shows the screens' resolutions.
- A list of the titles of the open windows, which can be copied to the clipboard.

<a id="en-missing"></a>

### What is missing

- Capturing a screen, a window or an area.
- Finishing the second version, made with WinUI. It contains code for several capture modes, but it does not build.
- Automated tests and screenshots of the app.

<a id="en-building"></a>

### Requirements and building

You need Windows and the [.NET 10 SDK](https://dotnet.microsoft.com/download). There are no downloads: you build it from the source code.

```powershell
git clone https://github.com/croketworld/Tallazo.git
cd Tallazo
dotnet build Tallazo/Tallazo/Tallazo.vbproj --configuration Release
```

<a id="en-code"></a>

### Code

| Folder | Contents |
| --- | --- |
| `Tallazo/Tallazo` | Current window, in Visual Basic. It builds |
| `Tallazo/Tallazo(winUI)` | Version with WinUI. It does not build |
| `Tallazo/Tallazo(winUI_Package)` | Project for packaging the WinUI version |

<a id="en-licence"></a>

### Credits and licence

Created by [CroketWorld](https://croket.tech). MIT licence: see [LICENSE.txt](LICENSE.txt).

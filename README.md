# MiPrimerMVC

Proyecto ASP.NET Core MVC de práctica. Gestiona una lista de productos en memoria,
con operaciones de **listar**, **crear** y **eliminar**, validación de datos en
cliente y servidor, y protección CSRF mediante `AntiForgeryToken`.

## Requisitos previos

- [.NET SDK 8.0](https://dotnet.microsoft.com/download/dotnet/8.0) o superior
  (si tienes una versión más nueva del SDK, por ejemplo .NET 10, puedes
  cambiar `<TargetFramework>` en `MiPrimerMVC.csproj` a esa versión, ej. `net10.0`)
- Editor recomendado: [Visual Studio Code](https://code.visualstudio.com/) con la
  extensión **C# Dev Kit**

Verifica tu instalación:
```bash
dotnet --version
```

## Cómo ejecutar el proyecto

1. Clona o descarga el repositorio y entra en la carpeta del proyecto:
   ```bash
   cd MiPrimerMVC
   ```

2. Restaura las dependencias:
   ```bash
   dotnet restore
   ```

3. Compila el proyecto (opcional, `dotnet run` lo hace automáticamente):
   ```bash
   dotnet build
   ```

4. Ejecuta la aplicación:
   ```bash
   dotnet run
   ```

5. Abre el navegador en la URL que indique la terminal, normalmente:
   ```
   http://localhost:5080
   ```
   Serás redirigido automáticamente a `/Producto`.

### Ejecutar con el depurador en VS Code
Abre la carpeta del proyecto en VS Code y presiona `F5`. La primera vez te pedirá
elegir el entorno **.NET**; esto generará una carpeta `.vscode` con la configuración
de lanzamiento y depuración.

## Funcionalidades

| Acción              | Ruta                      | Método | Descripción                                                  |
|---------------------|---------------------------|--------|----------------------------------------------------------------|
| Listar productos    | `/Producto` o `/Producto/Index` | GET    | Muestra la tabla con todos los productos                |
| Nuevo producto      | `/Producto/Create`        | GET    | Muestra el formulario de creación                              |
| Guardar producto    | `/Producto/Create`        | POST   | Valida y guarda el producto (con `[ValidateAntiForgeryToken]`) |
| Confirmar borrado   | `/Producto/Delete/{id}`   | GET    | Muestra una pantalla de confirmación antes de eliminar          |
| Eliminar producto   | `/Producto/Delete/{id}`   | POST   | Elimina el producto (con `[ValidateAntiForgeryToken]`)         |

## Validación

- **Cliente**: usa jQuery Validation + jQuery Validation Unobtrusive (cargados vía CDN
  en `_ValidationScriptsPartial.cshtml`), generando feedback instantáneo basado en las
  Data Annotations del modelo `Producto`.
- **Servidor**: cada acción `POST` revisa `ModelState.IsValid` antes de procesar los
  datos, garantizando que la validación se cumpla incluso si el cliente tiene
  JavaScript deshabilitado o el formulario es manipulado.
- **CSRF**: tanto `Create` como `Delete` están protegidos con
  `@Html.AntiForgeryToken()` en la vista y `[ValidateAntiForgeryToken]` en el
  controlador.

## Estructura del proyecto

```
MiPrimerMVC/
├── Controllers/
│   ├── HomeController.cs
│   └── ProductoController.cs
├── Models/
│   ├── Producto.cs
│   └── ErrorViewModel.cs
├── Views/
│   ├── Producto/
│   │   ├── Index.cshtml
│   │   ├── Create.cshtml
│   │   └── Delete.cshtml
│   ├── Shared/
│   │   ├── _Layout.cshtml
│   │   ├── _ValidationScriptsPartial.cshtml
│   │   └── Error.cshtml
│   ├── _ViewImports.cshtml
│   └── _ViewStart.cshtml
├── Program.cs
└── MiPrimerMVC.csproj
```

## Notas

Los datos se almacenan en una lista estática en memoria dentro de
`ProductoController` (no hay base de datos configurada). Esto significa que la
lista de productos se reinicia cada vez que se detiene y vuelve a ejecutar la
aplicación. Para persistencia real, el siguiente paso sería integrar
Entity Framework Core con una base de datos (SQL Server, SQLite, etc.).

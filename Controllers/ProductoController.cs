using Microsoft.AspNetCore.Mvc;
using MiPrimerMVC.Models;

namespace MiPrimerMVC.Controllers
{
    public class ProductoController : Controller
    {
        // Lista estática en memoria simulando una "base de datos" para esta demo.
        // En un proyecto real esto sería reemplazado por un DbContext (EF Core) inyectado por DI.
        private static readonly List<Producto> _productos = new()
        {
            new Producto
            {
                Id = 1,
                Nombre = "Teclado mecánico",
                Descripcion = "Teclado mecánico retroiluminado RGB",
                Precio = 49.99m,
                Stock = 25,
                Codigo = "TEC-0001",
                FechaRegistro = DateTime.Now.AddDays(-10)
            },
            new Producto
            {
                Id = 2,
                Nombre = "Mouse inalámbrico",
                Descripcion = "Mouse ergonómico con sensor óptico",
                Precio = 19.50m,
                Stock = 60,
                Codigo = "MOU-0002",
                FechaRegistro = DateTime.Now.AddDays(-5)
            }
        };

        // GET: /Producto o /Producto/Index
        public IActionResult Index()
        {
            return View(_productos);
        }

        // GET: /Producto/Create
        public IActionResult Create()
        {
            // Se envía un modelo nuevo con la fecha actual para precargar el formulario
            var producto = new Producto { FechaRegistro = DateTime.Now };
            return View(producto);
        }

        // POST: /Producto/Create
        // [ValidateAntiForgeryToken] verifica que el token generado por @Html.AntiForgeryToken()
        // en la vista coincida con el enviado en el POST, protegiendo contra ataques CSRF.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Producto producto)
        {
            // Validación adicional manual: evita códigos duplicados (regla de negocio,
            // no cubierta por Data Annotations)
            if (_productos.Any(p => p.Codigo == producto.Codigo))
            {
                ModelState.AddModelError(nameof(producto.Codigo), "Ya existe un producto con este código.");
            }

            // Verificación de validación server-side: si el modelo no cumple
            // con las Data Annotations (o las reglas manuales añadidas arriba),
            // ModelState.IsValid será false y se vuelve a mostrar el formulario
            // con los mensajes de error, sin necesidad de JavaScript.
            if (!ModelState.IsValid)
            {
                return View(producto);
            }

            producto.Id = _productos.Count == 0 ? 1 : _productos.Max(p => p.Id) + 1;
            _productos.Add(producto);

            TempData["Mensaje"] = $"Producto '{producto.Nombre}' creado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Producto/Delete/5
        // Muestra una página de confirmación ANTES de borrar. No elimina nada todavía:
        // eliminar con un simple GET sería peligroso (links, prefetch del navegador,
        // crawlers, etc. podrían disparar el borrado sin que el usuario lo pida).
        public IActionResult Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var producto = _productos.FirstOrDefault(p => p.Id == id);
            if (producto == null)
            {
                return NotFound();
            }

            return View(producto);
        }

        // POST: /Producto/Delete/5
        // El borrado real solo ocurre aquí, vía POST.
        // [ValidateAntiForgeryToken] exige que el token oculto generado por
        // @Html.AntiForgeryToken() en Delete.cshtml coincida con el que el servidor
        // espera, protegiendo la acción contra ataques CSRF.
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var producto = _productos.FirstOrDefault(p => p.Id == id);

            // Validación server-side: el producto podría ya no existir
            // (por ejemplo, si otro usuario lo borró un instante antes).
            if (producto == null)
            {
                TempData["MensajeError"] = "El producto que intenta eliminar ya no existe.";
                return RedirectToAction(nameof(Index));
            }

            _productos.Remove(producto);

            TempData["Mensaje"] = $"Producto '{producto.Nombre}' eliminado correctamente.";
            return RedirectToAction(nameof(Index));
        }
    }
}

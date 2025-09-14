#	

# Prompts utilizados para el desarrollo del proyecto Item Detail API

Este archivo documenta los diferentes prompts y solicitudes realizados a herramientas de inteligencia artificial (como GitHub Copilot) para acelerar y mejorar el desarrollo del proyecto.

---

## Prompts para generación de código

- **Diseño de servicios y controladores:**
  > Crea un controlador en .NET 8 que exponga un endpoint GET para obtener el detalle de un producto por ID, leyendo los datos desde un archivo JSON.

- **Mapeo de entidades a DTOs:**
  > Genera un perfil de AutoMapper para mapear la entidad Product a ProductDto, incluyendo propiedades anidadas como Seller, Category y Details.

- **Manejo de errores:**
  > Agrega manejo de errores global en la API para devolver respuestas 404 cuando el producto no exista y 500 para errores inesperados.

- **Pruebas unitarias:**
  > Crea pruebas unitarias usando xUnit y Moq para el servicio ProductService, cubriendo los casos de producto encontrado, no encontrado, vendedor/categoría nulos y errores de repositorio.

- **Documentación y archivos auxiliares:**
  > Genera un README.md completo para un proyecto .NET 8 que expone una API RESTful, incluyendo instrucciones de instalación, ejecución, pruebas, estructura del proyecto y decisiones arquitectónicas.
  > Crea un archivo run.md con instrucciones paso a paso para instalar, ejecutar y probar la API, incluyendo cómo acceder a Swagger.
  > Arma el archivo prompts.md con los diferentes prompts utilizados durante el desarrollo.

---

## Prompts para refactorización y buenas prácticas

- Sugiere mejoras para el manejo de dependencias y la inyección de servicios en un proyecto .NET 8.
- ¿Cómo puedo asegurar que los objetos anidados en el DTO nunca sean null aunque la entidad relacionada no exista?
- ¿Qué debo incluir en la documentación para cumplir con buenas prácticas de APIs REST?
- Mejora el archivo README.md para que sea más claro y profesional.
- Haz el archivo run.md autocontenible y claro para cualquier usuario.

---

## Prompts para solución de problemas

- ¿Por qué recibo un error de inyección de dependencias con AutoMapper en .NET 8 y cómo lo soluciono?
- ¿Cómo configuro el mock de IMapper en pruebas unitarias para que devuelva objetos personalizados?
- ¿Por qué mi test falla con Assert.NotNull() y cómo lo soluciono para que los objetos anidados nunca sean null?
- ¿Cómo adapto los tests para cubrir casos de vendedor o categoría nulos en el resultado?

---

## Notas

- Todos los prompts fueron adaptados y refinados según las necesidades del proyecto y las respuestas obtenidas.
- Se utilizó GitHub Copilot como asistente principal para generación y revisión de código, así como para la documentación.
- Se documentaron los prompts más relevantes para la trazabilidad y transparencia del proceso de desarrollo.

---
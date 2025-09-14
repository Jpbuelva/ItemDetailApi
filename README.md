 
# Item Detail API

## Descripción

Este proyecto es una API backend desarrollada en .NET 8 que provee todos los datos necesarios para soportar una página de detalle de producto, inspirada en MercadoLibre. La API entrega eficazmente los detalles del producto y la información relacionada, siguiendo buenas prácticas de desarrollo backend.

## Características

- **Endpoint principal** para obtener el detalle de un producto.
- Persistencia de datos en archivos locales JSON (no se utiliza base de datos real).  
  Los archivos utilizados para la persistencia son:
  - `products.json`: contiene la información de los productos.
  - `sellers.json`: contiene la información de los vendedores.
  - `categories.json`: contiene la información de las categorías.
  Todos estos archivos se encuentran en la ruta `src/ItemDetailApi.Infrastructure/Data/`.
- Manejo de errores robusto.
- Pruebas unitarias para la lógica principal.
- Código organizado y fácil de mantener.

## Endpoints

### Obtener detalle de producto

```
GET /api/products/{id}
```

**Respuesta exitosa:**

```
{
  "product": {
    "id": "string",
    "title": "string",
    "price": 0,
    "originalPrice": 0,
    "condition": "string",
    "stock": 0,
    "freeShipping": true,
    "description": "string",
    "images": ["string"],
    "seller": { /* SellerDto */ },
    "category": { /* CategoryDto */ },
    "details": { /* ProductDetailsDto */ },
    "createdAt": "string",
    "updatedAt": "string"
  }
}
```

**Errores posibles:**
- 404 Not Found: Producto no encontrado.
- 500 Internal Server Error: Error inesperado en el servidor.

## Instalación, Ejecución y Pruebas

Consulta el archivo [`run.md`](./run.md) para instrucciones detalladas sobre cómo instalar dependencias, ejecutar la API y correr las pruebas unitarias.

## Estructura del Proyecto

- `src/ItemDetailApi.WebApi`: Proyecto principal de la API.
- `src/ItemDetailApi.Application`: Lógica de aplicación y DTOs.
- `src/ItemDetailApi.Core`: Entidades y contratos.
- `src/ItemDetailApi.Infrastructure`: Repositorios basados en archivos JSON.
- `src/ItemDetailApi.Tests`: Pruebas unitarias.

## Decisiones Arquitectónicas

- **.NET 8** por su robustez y soporte a largo plazo.
- **Persistencia en archivos JSON** para cumplir con la restricción de no usar bases de datos reales.
- **AutoMapper** para simplificar el mapeo entre entidades y DTOs.
- **Inyección de dependencias** para facilitar pruebas y mantenimiento.
- **Swagger** para documentación automática de la API.

## Estrategia Técnica

- Se eligió .NET 8 por su madurez y soporte de herramientas modernas.
- Se usó AutoMapper para reducir código repetitivo en el mapeo de objetos.
- Se implementaron pruebas unitarias con xUnit y Moq.
- Se utilizó GitHub Copilot y otras herramientas de IA para acelerar el desarrollo y mejorar la calidad del código.

## Herramientas de IA y Productividad

- Se usó GitHub Copilot para generación de código y sugerencias.
- Los prompts utilizados se encuentran en el archivo `prompts.md`.

---
 
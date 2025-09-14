
# run.md

# Ejecución y pruebas del proyecto Item Detail API

Este documento contiene **todas las instrucciones necesarias** para instalar, ejecutar y probar el proyecto de backend Item Detail API.

---

## Requisitos previos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) instalado.
- (Opcional) Visual Studio 2022, Visual Studio Code o cualquier editor compatible con .NET.

---

## Pasos para instalar y ejecutar la API

1. **Clona el repositorio o descomprime el archivo zip del proyecto.**

2. **Abre una terminal en la raíz del proyecto.**

3. **Restaura los paquetes NuGet:**
```
   dotnet restore
```

4. **Ejecuta la API:**
```
   dotnet run --project src/ItemDetailApi.WebApi
```

> **Nota:** El puerto puede variar según tu configuración local. Observa la consola al iniciar la API o revisa el archivo `launchSettings.json` para confirmar la URL y el puerto. Ejemplo común:  
> http://localhost:5275/swagger/index.html

5. **Accede a la documentación interactiva (Swagger):**
- Abre tu navegador y navega a la URL mostrada en la consola, por ejemplo:  
  [http://localhost:5275/swagger/index.html](http://localhost:5275/swagger/index.html)
- Desde Swagger puedes probar todos los endpoints de la API.

---

## Pruebas unitarias

Para ejecutar las pruebas unitarias:
```
dotnet test
```
Esto ejecutará todos los tests definidos en el proyecto `src/ItemDetailApi.Tests`.

---

## Notas adicionales

- Los datos de productos, vendedores y categorías se almacenan en archivos JSON dentro de `src/ItemDetailApi.Infrastructure/Data`.
- Puedes modificar o agregar productos editando los archivos JSON correspondientes.
- No es necesario configurar una base de datos.

---

## Solución de problemas

- **SDK de .NET 8:** Verifica que esté instalado correctamente ejecutando `dotnet --version`.
- **Conflictos de puertos:** Cambia el puerto en `launchSettings.json` o usa variables de entorno.
- **Errores de dependencias:** Asegúrate de ejecutar `dotnet restore` antes de compilar o correr la API.
- **Dudas sobre endpoints:** Consulta la documentación Swagger incluida.

---
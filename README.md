# Biblioteca UTN – App móvil maestro-detalle (.NET MAUI + SQLite)

Aplicación para registrar **autores** y los **libros** de cada autor. Los datos se guardan en el dispositivo en una base SQLite con dos tablas relacionadas:

| Tabla | Rol | Campos |
|---|---|---|
| `Autores` | Maestro | Id, Nombre, Nacionalidad, Observaciones |
| `Libros` | Detalle | Id, Título, Género, Año, Ejemplares, AutorId (FK → Autores) |

## Guía de uso

### 1. Pantalla principal: lista de autores
Muestra cada autor con su Id, su nacionalidad y cuántos libros tiene. Use el buscador para filtrar por nombre. Desde aquí puede crear un autor (**+ Nuevo autor**) o ver todos los libros (**Ver todos los libros**).

<img src="docs/capturas/01_autores.jpg" width="280">

### 2. Registrar un autor
Pulse **+ Nuevo autor**, complete el nombre y la nacionalidad (obligatorios) y pulse **Guardar autor**. El Id se genera automáticamente.

<img src="docs/capturas/02_nuevo_autor.jpg" width="280"> <img src="docs/capturas/03_autor_creado.jpg" width="280">

### 3. Ver y editar un autor con sus libros
Toque un autor en la lista. Arriba puede modificar sus datos (**Guardar autor**) y abajo aparece la lista de sus libros. **Volver a autores** regresa a la pantalla principal.

<img src="docs/capturas/07_editar_autor.jpg" width="280"> <img src="docs/capturas/04_detalle_autor.jpg" width="280">

### 4. Agregar un libro
En la pantalla del autor pulse **+ Agregar libro**. Los Id del libro y del autor se completan solos. Llene el título, el género, el año y los ejemplares, y pulse **Guardar libro**. Para editar un libro, tóquelo en la lista.

<img src="docs/capturas/05_nuevo_libro.jpg" width="280"> <img src="docs/capturas/06_libro_registrado.jpg" width="280">

### 5. Eliminar
Pulse **Eliminar autor** o **Eliminar libro** y confirme. Si elimina un autor, también se eliminan sus libros.

<img src="docs/capturas/08_eliminar.jpg" width="280"> <img src="docs/capturas/09_eliminado.jpg" width="280">

## Cómo ejecutar
1. Abrir `MauiAppBiblioteca.slnx` en Visual Studio (con la carga de trabajo .NET MAUI).
2. Elegir el destino (emulador Android o Windows Machine) y ejecutar.

**Tecnologías:** .NET MAUI (.NET 10), SQLite (`Microsoft.Data.Sqlite`) y Dapper.

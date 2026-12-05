# Sistema de Gestión de Mantenimientos Vehiculares

## Descripción
Aplicación web desarrollada en ASP.NET Core MVC para administrar los mantenimientos de vehículos. Permite registrar, consultar, editar, eliminar y cambiar el estado de los mantenimientos.

## Tecnologías utilizadas
- C#
- ASP.NET Core MVC (.NET 8)
- SQL Server
- ADO.NET
- Entity Framework Core (migraciones y estructura de base de datos)
- HTML, CSS y Bootstrap

## Arquitectura
El proyecto utiliza una arquitectura de tres capas:

- **Presentación:** controladores y vistas MVC.
- **Negocio:** servicios y validaciones.
- **Datos:** repositorios que realizan operaciones con SQL Server mediante ADO.NET.

## Funcionalidades
- Listar mantenimientos.
- Registrar mantenimientos.
- Editar mantenimientos.
- Eliminar mantenimientos con confirmación.
- Cambiar el estado de los mantenimientos.
- Seleccionar vehículos y tipos de mantenimiento desde la base de datos.
- Validar los datos ingresados.
- Mantener la información almacenada en SQL Server.

## Base de datos
Nombre: `Deber2`

Tablas principales:
- `Vehiculos`
- `TiposMantenimiento`
- `Mantenimientos`

La tabla `Mantenimientos` mantiene relaciones mediante claves foráneas con las tablas de vehículos y tipos de mantenimiento.

## Configuración e instalación

1. Clonar o descargar el repositorio.
2. Abrir la solución en Visual Studio 2022.
3. Crear o configurar la base de datos SQL Server.
4. Ejecutar el script `Deber2.sql` en SQL Server Management Studio.
5. Configurar la cadena de conexión en `appsettings.json` según el servidor SQL Server local:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.\\SQLEXPRESS01;Database=Deber2;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
  }
}
```

6. Restaurar los paquetes NuGet.
7. Ejecutar el proyecto desde Visual Studio.

## Ejecución
La aplicación se ejecuta localmente mediante Visual Studio y permite acceder al módulo de mantenimientos desde la página principal.

## Autor
Andrew Ortiz

## Base de datos
El proyecto incluye el archivo `Deber2.sql` con el esquema y los datos iniciales de la base de datos.
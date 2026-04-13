Task API - Gestion de Tareas Personales
========================================

API minima para gestionar tareas personales. Cada tarea pertenece a un
usuario y solo el dueno puede verla, editarla o eliminarla. La identidad
del usuario se extrae directamente del token JWT, sin parametros adicionales.


MODELO DE DATOS
---------------

Users
    Id           int         clave primaria
    Username     varchar     unico
    Password     varchar     hash BCrypt

Tasks
    Id           int         clave primaria
    Title        varchar     descripcion de la tarea
    IsCompleted  bool        false por defecto
    UserId       int         clave foranea hacia Users


ESTRUCTURA DEL PROYECTO
-----------------------

TaskApi/
    TaskApi.sln
    TaskApi.csproj
    Program.cs
    appsettings.json
    Properties/
        launchSettings.json
    Models/
        User.cs
        TaskItem.cs
        DTOs.cs
    Data/
        AppDbContext.cs
    Services/
        JwtService.cs
    Controllers/
        AuthController.cs
        TaskController.cs


REQUISITOS
----------

- .NET 10
- PostgreSQL
- Visual Studio 2022+
- dotnet-ef instalado globalmente


PASO 1 - CREAR LA BASE DE DATOS
--------------------------------

En pgAdmin o psql ejecutar:

    CREATE DATABASE task_api;


PASO 2 - CONFIGURAR LA CONEXION
---------------------------------

Abrir appsettings.json y reemplazar TU_PASSWORD_AQUI con la contraseña
de PostgreSQL --> En mi caso es 1234


PASO 3 - INSTALAR HERRAMIENTA EF (solo la primera vez)
--------------------------------------------------------

    dotnet tool install --global dotnet-ef


PASO 4 - MIGRAR
----------------

    dotnet restore TaskApi.csproj
    dotnet ef migrations add InitialCreate --project TaskApi.csproj
    dotnet ef database update --project TaskApi.csproj


PASO 5 - EJECUTAR
------------------

    dotnet run --project TaskApi.csproj --environment Development

Abrir: http://localhost:5000/swagger


ENDPOINTS
---------

Autenticacion (sin token):

    POST /api/auth/register       Registrar usuario
    POST /api/auth/login          Iniciar sesion, devuelve JWT
    GET  /api/auth/generar-hash   Genera hash BCrypt de una contrasena

Tareas (requieren token - cada usuario ve solo las suyas):

    GET    /api/task              Listar mis tareas
    GET    /api/task/{id}         Ver una tarea mia
    POST   /api/task              Crear tarea
    PUT    /api/task/{id}         Actualizar titulo de una tarea
    PATCH  /api/task/{id}/completar  Marcar tarea como completada
    DELETE /api/task/{id}         Eliminar tarea


COMO USAR EN SWAGGER
---------------------

1. Registrar un usuario:
   POST /api/auth/register
   { "username": "jorge", "password": "1234" }

2. Hacer login:
   POST /api/auth/login
   { "username": "juan", "password": "1234" }

3. Copiar el token de la respuesta, que en mi caso me arrojo el siguiente: "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiIxIiwiaHR0cDovL3NjaGVtYXMueG1sc29hcC5vcmcvd3MvMjAwNS8wNS9pZGVudGl0eS9jbGFpbXMvbmFtZSI6ImpvcmdlIiwianRpIjoiMWI5ODAyZGQtYzY0MS00ZTY1LTgzMDgtZjcwODA3N2Y0NjEyIiwiZXhwIjoxNzc2MTExNzkyLCJpc3MiOiJUYXNrQXBpLkFQSSIsImF1ZCI6IlRhc2tBcGkuQ2xpZW50In0.QsKNvy9rJF5lnLyK6LtNDqtz_5XMpDzDxlC6eWEY4mg"

4. Hacer clic en Authorize en Swagger.

5. Escribir: Bearer seguido del token.

6. Crear tareas con POST /api/task:
   { "title": "Estudiar para el parcial" }

7. Si registras otro usuario y haces login con el,
   no podra ver las tareas del primero.
   Los endpoints devuelven 404 si intentas acceder
   a una tarea que no te pertenece.


MECANISMO DE AISLAMIENTO POR USUARIO
--------------------------------------

El token JWT contiene el ID del usuario en el claim "sub".
Al recibir cada peticion, el controlador extrae ese ID del token
y filtra las consultas con WHERE UserId = {id}.

No existe ningun parametro para indicar el usuario. El sistema
lo determina automaticamente desde el token. Si un usuario
intenta acceder a la tarea de otro por ID, recibe 404.



/// <summary>Generar hash BCrypt — solo para pruebas</summary>
[HttpGet("generar-hash")]
public IActionResult GenerarHash([FromQuery] string password)
{
    string hash = BCrypt.Net.BCrypt.HashPassword(password, workFactor: 11);
    return Ok(new { password, hash });
}

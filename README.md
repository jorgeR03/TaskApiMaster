Task API - Gestion de Tareas Personales

========================================



API minima para gestionar tareas personales. Cada tarea pertenece a un

usuario y solo el dueno puede verla, editarla o eliminarla. La identidad

del usuario se extrae directamente del token JWT, sin parametros adicionales.





MODELO DE DATOS

\---------------



Users

&#x20;   Id           int         clave primaria

&#x20;   Username     varchar     unico

&#x20;   Password     varchar     hash BCrypt



Tasks

&#x20;   Id           int         clave primaria

&#x20;   Title        varchar     descripcion de la tarea

&#x20;   IsCompleted  bool        false por defecto

&#x20;   UserId       int         clave foranea hacia Users





ESTRUCTURA DEL PROYECTO

\-----------------------



TaskApi/

&#x20;   TaskApi.sln

&#x20;   TaskApi.csproj

&#x20;   Program.cs

&#x20;   appsettings.json

&#x20;   Properties/

&#x20;       launchSettings.json

&#x20;   Models/

&#x20;       User.cs

&#x20;       TaskItem.cs

&#x20;       DTOs.cs

&#x20;   Data/

&#x20;       AppDbContext.cs

&#x20;   Services/

&#x20;       JwtService.cs

&#x20;   Controllers/

&#x20;       AuthController.cs

&#x20;       TaskController.cs





REQUISITOS

\----------



\- .NET 10

\- PostgreSQL

\- Visual Studio 2022+

\- dotnet-ef instalado globalmente





PASO 1 - CREAR LA BASE DE DATOS

\--------------------------------



En pgAdmin o psql ejecutar:



&#x20;   CREATE DATABASE task\_api;





PASO 2 - CONFIGURAR LA CONEXION

\---------------------------------



Abrir appsettings.json y reemplazar TU\_PASSWORD\_AQUI con la contraseña

de PostgreSQL --> En mi caso es 1234





PASO 3 - INSTALAR HERRAMIENTA EF (solo la primera vez) (*Esto en mi caso*). 

\--------------------------------------------------------



&#x20;   dotnet tool install --global dotnet-ef





PASO 4 - MIGRAR, (*Aquí podremos ver como se crean automáticamente las tablas correspondientes en la base de datos*). 

\----------------



&#x20;   dotnet restore TaskApi.csproj

&#x20;   dotnet ef migrations add InitialCreate --project TaskApi.csproj

&#x20;   dotnet ef database update --project TaskApi.csproj





PASO 5 - EJECUTAR

\------------------



&#x20;   dotnet run --project TaskApi.csproj --environment Development --> Claramente también lo podemos hacer desde el botón de visual o con la tecla F5. 



Abrir: http://localhost:5000/swagger





ENDPOINTS

\---------



Autenticacion (sin token):



&#x20;   POST /api/auth/register       Registrar usuario

&#x20;   POST /api/auth/login          Iniciar sesion, devuelve JWT

&#x20;   GET  /api/auth/generar-hash   Genera hash BCrypt de una contrasena



Tareas (requieren token - cada usuario ve solo las suyas):



&#x20;   GET    /api/task              Listar mis tareas

&#x20;   GET    /api/task/{id}         Ver una tarea mia

&#x20;   POST   /api/task              Crear tarea

&#x20;   PUT    /api/task/{id}         Actualizar titulo de una tarea

&#x20;   PATCH  /api/task/{id}/completar  Marcar tarea como completada

&#x20;   DELETE /api/task/{id}         Eliminar tarea





COMO USAR EN SWAGGER

\---------------------



1\. Registrar un usuario:

&#x20;  POST /api/auth/register

&#x20;  { "username": "jorge", "password": "1234" }



2\. Hacer login:

&#x20;  POST /api/auth/login

&#x20;  { "username": "juan", "password": "1234" }



3\. Copiar el token de la respuesta, que en mi caso me arrojo el siguiente: "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiIxIiwiaHR0cDovL3NjaGVtYXMueG1sc29hcC5vcmcvd3MvMjAwNS8wNS9pZGVudGl0eS9jbGFpbXMvbmFtZSI6ImpvcmdlIiwianRpIjoiMWI5ODAyZGQtYzY0MS00ZTY1LTgzMDgtZjcwODA3N2Y0NjEyIiwiZXhwIjoxNzc2MTExNzkyLCJpc3MiOiJUYXNrQXBpLkFQSSIsImF1ZCI6IlRhc2tBcGkuQ2xpZW50In0.QsKNvy9rJF5lnLyK6LtNDqtz\_5XMpDzDxlC6eWEY4mg"



4\. Hacer clic en Authorize en Swagger.



5\. Escribir: Bearer seguido del token.



6\. Crear tareas con POST /api/task:

&#x20;  { "title": "Estudiar para el parcial" }



7\. Si registras otro usuario y haces login con el,

&#x20;  no podra ver las tareas del primero.

&#x20;  Los endpoints devuelven 404 si intentas acceder

&#x20;  a una tarea que no te pertenece.





MECANISMO DE AISLAMIENTO POR USUARIO

\--------------------------------------



El token JWT contiene el ID del usuario en el claim "sub".

Al recibir cada peticion, el controlador extrae ese ID del token

y filtra las consultas con WHERE UserId = {id}



No existe ningun parametro para indicar el usuario. El sistema

lo determina automaticamente desde el token. Si un usuario

intenta acceder a la tarea de otro por ID, recibe 404, ya que no le corresponde





En la configuración TaskApi.csproj podremos ver los versionamientos que se usaron, en este caso en mi maquina tengo la ultima versión del visual de Microsoft con .net10


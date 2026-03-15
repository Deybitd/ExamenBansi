# Examen API

Aplicación CRUD desarrollada en **.NET 10** que implementa una **Arquitectura Limpia (Clean Architecture)** con autenticación **JWT**, acceso a datos mediante **Entity Framework Core** y **ADO.NET** con stored procedures, y un frontend **MVC** integrado.

---

## Arquitectura del Proyecto

La solución sigue los principios de Clean Architecture, separando responsabilidades en las siguientes capas:

```
Examen.sln
├── Examen.Domain            → Entidades y contratos (interfaces de repositorio)
├── Examen.Application       → DTOs, interfaces de servicio y lógica de negocio
├── Examen.Infrastructure    → Implementación con Entity Framework Core (DbContext, repositorio EF)
├── Examen.SP                → Implementación alternativa con ADO.NET y stored procedures
├── Examen.API               → API REST con autenticación JWT
├── Examen.FrontEndMVC       → Frontend MVC con Bootstrap y consumo de la API
├── Examen.Tests             → Pruebas unitarias con xUnit y Moq
└── ScriptsSQL               → Scripts de base de datos (tabla y stored procedures)
```

### Flujo de dependencias

```
FrontEndMVC → API → Application → Domain
                       ↑
              Infrastructure / SP
```

Las capas internas (`Domain`, `Application`) no dependen de las externas, respetando la inversión de dependencias.

---

## Tecnologías Utilizadas

| Tecnología | Uso |
|---|---|
| **.NET 10** | Framework base de toda la solución |
| **ASP.NET Core Web API** | Exposición de endpoints REST |
| **ASP.NET Core MVC** | Frontend web con Razor Views |
| **Entity Framework Core 10** | ORM para acceso a datos (CRUD con transacciones) |
| **ADO.NET + SqlClient** | Acceso a datos mediante stored procedures |
| **JWT (JSON Web Tokens)** | Autenticación y autorización de la API |
| **SQL Server** | Motor de base de datos |
| **xUnit + Moq** | Framework de pruebas unitarias |
| **Bootstrap 5** | Estilos del frontend MVC |

---

## Autenticación JWT

La API utiliza autenticación basada en tokens JWT. Para obtener un token:

```http
POST /api/Auth/login
Content-Type: application/json

{
  "username": "<usuario>",
  "password": "<contraseña>"
}
```

Respuesta exitosa:

```json
{
  "token": "eyJhbGciOiJIUzI1NiIs...",
  "expiration": "2026-03-14T12:00:00Z"
}
```

Todos los endpoints de `/api/Examen` requieren el header `Authorization: Bearer <token>`.

---

## Endpoints de la API

| Método | Ruta | Descripción |
|---|---|---|
| `POST` | `/api/Auth/login` | Obtener token JWT |
| `GET` | `/api/Examen` | Consultar todos los exámenes |
| `POST` | `/api/Examen` | Agregar un examen |
| `PUT` | `/api/Examen` | Actualizar un examen |
| `DELETE` | `/api/Examen/{id}` | Eliminar un examen por ID |

---

## Acceso a Datos

El proyecto ofrece **dos implementaciones** del repositorio `IExamenRepository`:

- **`ExamenEFRepository`** (Entity Framework Core): utiliza `DbContext` con transacciones explícitas.
- **`ExamenSPRepository`** (ADO.NET): ejecuta stored procedures (`spConsultar`, `spAgregar`, `spActualizar`, `spEliminar`) con `SqlCommand` y transacciones manuales.

La implementación activa se configura mediante inyección de dependencias en `Program.cs`.

---

## Base de Datos

### Tabla principal

```sql
CREATE TABLE tblExamen
(
    idExamen    INT IDENTITY(1,1) PRIMARY KEY,
    Nombre      VARCHAR(255) NOT NULL,
    Descripcion VARCHAR(255) NULL
);
```

### Stored Procedures incluidos

| Procedimiento | Operación |
|---|---|
| `spConsultar` | Consultar todos los registros |
| `spAgregar` | Insertar un nuevo registro |
| `spActualizar` | Actualizar un registro existente |
| `spEliminar` | Eliminar un registro por ID |

Los scripts se encuentran en la carpeta `ScriptsSQL/`.

---

## Pruebas Unitarias

El proyecto `Examen.Tests` incluye pruebas con **xUnit** y **Moq** organizadas por capa:

```
Examen.Tests
├── API/                   → Tests de controladores (Auth, Examen)
├── Application/           → Tests del servicio de negocio
├── Infrastructure/        → Tests del repositorio EF (con InMemory DB)
└── MVC/                   → Tests del controlador MVC
```

Ejecutar las pruebas:

```bash
dotnet test
```

---

## Requisitos Previos

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- SQL Server (local o remoto)

---

## Configuración

1. **Clonar el repositorio**

```bash
git clone <url-del-repositorio>
cd Examen
```

2. **Configurar la cadena de conexión y credenciales JWT** en `Examen.API/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=<servidor>;Database=<base_de_datos>;Trusted_Connection=true;TrustServerCertificate=true"
  },
  "Jwt": {
    "Key": "<clave-secreta-de-al-menos-32-caracteres>",
    "Issuer": "ExamenAPI",
    "Audience": "ExamenClient",
    "ExpireMinutes": "60"
  },
  "ApiCredentials": {
    "Username": "<usuario>",
    "Password": "<contraseña>"
  }
}
```

3. **Crear la base de datos** ejecutando los scripts de `ScriptsSQL/` en orden:
   - `tblExamen.sql`
   - `spConsultar.sql`
   - `spAgregar.sql`
   - `spActualizar.sql`
   - `spEliminar.sql`

4. **Ejecutar la API**

```bash
dotnet run --project Examen.API
```

5. **Ejecutar el frontend MVC** (en otra terminal)

```bash
dotnet run --project Examen.FrontEndMVC
```

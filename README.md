# MasterAdmin

API ASP.NET Core para administrar usuarios, autenticación JWT y acceso multi-tenant a bases de datos ERP dinámicas por tipo de contexto.

## Resumen de la arquitectura

La solución está separada en cuatro capas principales:

- `MasterAdmin`: API, controladores, middleware y configuración de arranque.
- `MasterAdmin.Application`: DTOs, puertos, validaciones y casos de uso.
- `MasterAdmin.Domain`: entidades, reglas de dominio y configuración compartida.
- `MasterAdmin.Infrastructure`: persistencia, migraciones, servicios JWT y factoría de contextos ERP.

La base principal de la aplicación usa `AppDbContext` y la conexión `ConnectionStrings:DefaultConnection`. Las conexiones a ERPs externos no se resuelven desde `appsettings` en runtime, sino desde la tabla `Tenants` de la base principal.

## Configuración y variables de entorno

### Base principal

La API arranca el `AppDbContext` con la cadena:

- `ConnectionStrings:DefaultConnection`

Ejemplo en variables de entorno:

```powershell
$env:ConnectionStrings__DefaultConnection="Server=...;Database=MasterAdmin;Trusted_Connection=True;TrustServerCertificate=True"
```

### Conexiones demo para scaffolding

En el repositorio existe la sección:

- `ExternalDemoConnections`

con claves `Adm`, `Con` y `Nom` en [MasterAdmin/appsettings.json](/c:/Temp/ac/developer/c#/MasterAdmin/MasterAdmin/appsettings.json).

Esas conexiones sirven como referencia para scaffolding o trabajo local sobre bases demo, pero el acceso ERP en ejecución se construye desde la tabla `Tenants`, no desde esa sección.

Si en tu documentación interna o scripts aparece `ErpDemoConnections`, ten en cuenta que en el estado actual del código la clave configurada es `ExternalDemoConnections`.

### JWT

La autenticación usa `JwtSettings` con:

- `SecretKey`
- `Issuer`
- `Audience`
- `ExpirationInMinutes`

## Autenticación

### Flujo de login

1. El cliente llama a `POST /api/auth/login` con `Username` y `Password`.
2. `LoginUserQueryHandler` busca el usuario por username y valida el password con `IPasswordHasher`.
3. Si el usuario existe y está activo, se genera un JWT inicial.
4. Ese primer token identifica al usuario, pero no incluye todavía el tenant seleccionado.

Request:

```json
{
  "username": "admin",
  "password": "secreto"
}
```

Respuesta:

```json
{
  "token": "<jwt>",
  "expiration": "2026-07-12T12:34:56Z",
  "username": "admin",
  "fullName": "Administrador"
}
```

### Obtención de token y claims

El token se genera en [MasterAdmin.Infrastructure/Services/JwtTokenGenerator.cs](/c:/Temp/ac/developer/c#/MasterAdmin/MasterAdmin.Infrastructure/Services/JwtTokenGenerator.cs) con estos claims base:

- `ClaimTypes.NameIdentifier`: `User.Id`
- `ClaimTypes.Name`: `User.Username`
- `ClaimTypes.GivenName`: `User.FullName`

Cuando el usuario selecciona un tenant, se agrega además:

- `TenantId`: identificador del tenant activo

### Selección de tenant

El flujo multi-tenant es de dos pasos:

1. Autenticar al usuario con `POST /api/auth/login`.
2. Consultar tenants disponibles por tipo con `GET /api/tenants/type/{type}` usando el token actual.
3. Seleccionar un tenant con `POST /api/auth/select-tenant`.
4. Recibir un nuevo JWT que sí contiene el claim `TenantId`.

Nota de implementación actual: el endpoint `select-tenant` usa el usuario presente en los claims, por lo que debe invocarse enviando `Authorization: Bearer <token>`. En el estado actual del código, el método no está decorado explícitamente con `[Authorize]`, aunque el flujo está diseñado para operar con un usuario autenticado.

Request:

```json
{
  "tenantId": 1
}
```

Respuesta:

```json
{
  "token": "<jwt-con-tenant>",
  "tenantId": 1,
  "tenantName": "Demo ADM"
}
```

Ese segundo token es el que deben usar los endpoints ERP. Si un endpoint hereda de `ErpControllerBase<T>` y el token no tiene `TenantId`, la API responde con error de autorización porque el tenant no fue seleccionado.

### Endpoint de perfil actual

`GET /api/auth/me` devuelve:

- `UserId`
- `Username`
- `FullName`

tomados directamente de los claims del token.

## Multi-tenant

### Cómo se almacenan las conexiones en `Tenants`

La tabla `Tenants` vive en la base principal y está mapeada en [MasterAdmin.Infrastructure/Persistence/AppDbContext.cs](/c:/Temp/ac/developer/c#/MasterAdmin/MasterAdmin.Infrastructure/Persistence/AppDbContext.cs). La entidad actual guarda:

- `Id`
- `Name`
- `Type`
- `Server`
- `DatabaseName`
- `Username`
- `Password`
- `IsActive`
- `CreatedAt`
- `UpdatedAt`

La regla de dominio en [MasterAdmin.Domain/Entities/Tenant.cs](/c:/Temp/ac/developer/c#/MasterAdmin/MasterAdmin.Domain/Entities/Tenant.cs) restringe `Type` a:

- `ADM`
- `CON`
- `NOM`

La conexión final se arma con `BuildConnectionString()` usando los datos guardados en cada registro de `Tenants`.

### Cómo la factoría construye contextos dinámicos

La factoría [MasterAdmin.Infrastructure/External/Factories/ExternalContextFactory.cs](/c:/Temp/ac/developer/c#/MasterAdmin/MasterAdmin.Infrastructure/External/Factories/ExternalContextFactory.cs) implementa `IErpContextFactory` y hace lo siguiente:

1. Busca el tenant por `tenantId` en la base principal.
2. Valida que exista y que `IsActive` sea `true`.
3. Construye la cadena de conexión desde el registro del tenant.
4. Resuelve el `DbContext` concreto según `tenant.Type`.
5. Crea una instancia dinámica con `DbContextOptions` y `UseSqlServer`.

Mapeo actual:

- `ADM` -> `AdmDbContext`
- `CON` -> `ConDbContext`
- `NOM` -> `NomDbContext`

Si el tipo no es soportado, la factoría lanza `NotSupportedException`.

## Tipos de contexto ERP

El proyecto ya distingue tres tipos de ERP:

- `ADM`: administrativo/comercial, resuelto con `AdmDbContext`
- `CON`: contabilidad, resuelto con `ConDbContext`
- `NOM`: nómina, resuelto con `NomDbContext`

En controladores:

- Los endpoints `ADM` viven bajo rutas como `api/adm/...`
- Los endpoints `CON` se esperan bajo `api/con/...`
- Los endpoints `NOM` se esperan bajo `api/nom/...`

Hoy existe un ejemplo implementado en [MasterAdmin/Controllers/ADMI/CustomersController.cs](/c:/Temp/ac/developer/c#/MasterAdmin/MasterAdmin/Controllers/ADMI/CustomersController.cs), mientras que las carpetas `CONT` y `NOMI` están preparadas pero todavía no contienen controladores.

## Cómo agregar un nuevo endpoint ERP

La forma recomendada es heredar de `ErpControllerBase<TContext>` y pedir el contexto con `GetContextAsync("TIPO")`.

Ejemplo para `ADM`:

```csharp
using MasterAdmin.Application.Ports;
using MasterAdmin.Infrastructure.External.Contexts;
using Microsoft.AspNetCore.Mvc;

namespace MasterAdmin.Controllers.ADMI
{
    [Route("api/adm/[controller]")]
    public class InvoicesController : ErpControllerBase<AdmDbContext>
    {
        public InvoicesController(IErpContextFactory contextFactory) : base(contextFactory) { }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var context = await GetContextAsync("ADM");
            return Ok(new
            {
                Message = "Usa aqui el DbSet del ERP ADM que corresponda.",
                ContextType = context.GetType().Name
            });
        }
    }
}
```

Puntos importantes:

- Hereda del contexto correcto: `AdmDbContext`, `ConDbContext` o `NomDbContext`.
- Usa la ruta coherente con el tipo: `api/adm`, `api/con` o `api/nom`.
- Llama `GetContextAsync("TIPO")` con el tipo esperado para forzar la validación del tenant.
- Usa el token posterior a `select-tenant`; el token del login inicial no basta.

`ErpControllerBase<T>` obtiene el `TenantId` desde el claim del JWT y delega la creación real a `IErpContextFactory`.

## Endpoints relevantes actuales

### Autenticación

- `POST /api/auth/login`
- `GET /api/auth/me`
- `POST /api/auth/select-tenant`

### Tenants

- `GET /api/tenants/type/{type}`

Devuelve tenants filtrados por `ADM`, `CON` o `NOM` para que el frontend pueda presentar la selección al usuario autenticado.

### Usuarios

- `POST /api/users`

Permite crear usuarios desde la API principal y requiere autenticación.

### ERP implementado hoy

- `GET /api/adm/customers`
- `POST /api/adm/customers`

## Otros puntos relevantes del proyecto

### Autorización por JWT

La API habilita `UseAuthentication()` y `UseAuthorization()` en [MasterAdmin/Program.cs](/c:/Temp/ac/developer/c#/MasterAdmin/MasterAdmin/Program.cs). Los controladores ERP heredan `[Authorize]` desde `ErpControllerBase<T>`.

### Manejo global de errores

La aplicación registra `GlobalExceptionMiddleware`, lo que centraliza la respuesta ante excepciones de dominio, validación o infraestructura.

### Swagger

Swagger está habilitado por defecto, por lo que el contrato HTTP puede inspeccionarse al levantar la API.

### Migraciones

Las migraciones de la base principal están en `MasterAdmin.Infrastructure/Migrations`. Cualquier cambio a `Users`, `Tenants` o `AuditLogs` debe reflejarse allí.

### Convención de nombres en base principal

`AppDbContext` aplica una convención `snake_case` para nombres físicos de tablas, columnas, claves e índices, aunque el mapeo de entidades siga usando nombres de dominio en C#.

### Consideración operativa sobre credenciales de tenant

Actualmente la entidad `Tenant` almacena `Username` y `Password` y construye la cadena de conexión directamente con esos valores. Eso implica que la seguridad de esas credenciales depende de la base principal y de cómo se administre su acceso.

## Flujo recomendado de consumo desde frontend o Postman

1. Crear o contar con un usuario activo.
2. Hacer `POST /api/auth/login`.
3. Guardar el token inicial.
4. Hacer `GET /api/tenants/type/ADM` o el tipo que aplique usando `Authorization: Bearer <token>`.
5. Hacer `POST /api/auth/select-tenant` con el `tenantId` elegido.
6. Reemplazar el token anterior por el nuevo token con claim `TenantId`.
7. Consumir endpoints ERP como `GET /api/adm/customers`.

## Estado actual de extensibilidad

La base ya permite crecer sin tocar el flujo de autenticación:

- Nuevos endpoints ERP pueden apoyarse en `ErpControllerBase<TContext>`.
- Nuevos tenants se agregan en la tabla `Tenants`.
- Nuevos tipos de ERP requerirían ampliar la validación de dominio y el switch de `ErpContextFactory`.
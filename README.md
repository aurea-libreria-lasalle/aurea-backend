# Áurea API

API REST de **Áurea**, librería en línea de clásicos de la literatura. Proyecto final de *Desarrollo de Servicios Web* (Universidad La Salle Bajío). La consume el frontend React del repositorio [aurea-frontend](https://github.com/aurea-libreria-lasalle/aurea-frontend).

- .NET 10 (C#), Entity Framework Core 10 con SQL Server, JWT Bearer con roles, Swagger y Postman.
- Arquitectura en capas: **Controllers → Services → Repositories → EF Core**, con interfaces registradas en `Program.cs`.
- No hay despliegue: la API corre en local en `http://localhost:5004`.

## Requisitos

| Herramienta | Versión |
|---|---|
| [.NET SDK](https://dotnet.microsoft.com/download) | 10 |
| SQL Server Express (instancia `SQLEXPRESS`, servicio en ejecución) | 2019 o superior |
| `dotnet-ef` | `dotnet tool install --global dotnet-ef` |
| Postman (opcional) | cualquiera reciente |

## Configuración (user-secrets)

Los secretos **no** van en el repositorio. El proyecto ya tiene un `UserSecretsId`; guarda los valores con:

```bash
cd Backend   # carpeta que contiene AureaApi.csproj
dotnet user-secrets set "ConnectionStrings:SqlServerConnection" "Server=localhost\SQLEXPRESS;Database=Aurea;Trusted_Connection=True;TrustServerCertificate=True"
dotnet user-secrets set "Jwt:Key" "<tu-llave-larga-y-aleatoria-de-32-o-mas-caracteres>"
dotnet user-secrets set "Jwt:Issuer" "AureaApi"
dotnet user-secrets set "Jwt:Audience" "AureaFrontend"
dotnet user-secrets set "Jwt:ExpiraMinutos" "120"
```

| Clave | Para qué sirve | Ejemplo |
|---|---|---|
| `ConnectionStrings:SqlServerConnection` | Conexión a SQL Server | `Server=localhost\SQLEXPRESS;Database=Aurea;...` |
| `Jwt:Key` | Llave con la que se firman los tokens | `<tu-llave>` (32+ caracteres) |
| `Jwt:Issuer` | Emisor del token | `AureaApi` |
| `Jwt:Audience` | Audiencia del token | `AureaFrontend` |
| `Jwt:ExpiraMinutos` | Duración del token (120 si no se define) | `120` |

Si falta la cadena de conexión o `Jwt:Key`, la API se detiene al arrancar con un mensaje que lo indica. El origen permitido por CORS (`http://localhost:5173`) está en `Program.cs`.

## Base de datos

```bash
dotnet ef database update
```

Aplica las migraciones de `Migrations/` y crea la base con datos semilla: un administrador, 3 categorías y 8 libros.

Usuario administrador de la semilla: `admin@aurea.local` — contraseña: [PENDIENTE: el equipo decide si se documenta la contraseña]

## Cómo correr

```bash
dotnet run --launch-profile http
```

Espera el mensaje `Now listening on: http://localhost:5004`. Las portadas de los libros se sirven desde `wwwroot/libros`.

### Swagger

`http://localhost:5004/swagger` (solo en entorno Development). Para probar rutas protegidas: haz `POST /api/auth/login`, copia el `token` de la respuesta, pulsa **Authorize** y pégalo (sin escribir `Bearer`).

### Postman

1. Importa `postman/Aurea.postman_collection.json` (Postman → Import).
2. Revisa las variables de la colección:

| Variable | Valor |
|---|---|
| `baseUrl` | `http://localhost:5004/api` |
| `token` | se llena sola al ejecutar *Login* |
| `adminPassword` | contraseña del administrador (vacía en el archivo; escríbela en tu copia local) |

3. Con la API corriendo, ejecuta la colección completa (**Run collection**) o por carpetas: Auth, Catálogo, Direcciones, Carrito, Pedidos y Admin. Son 31 pruebas que cubren éxito y error (correo duplicado, petición sin token, código postal inválido, cantidad mayor al stock, cliente en ruta de administrador).

## Estructura

```
AureaApi/
  Controllers/    solo HTTP: reciben el DTO, llaman al service y responden con el código correcto
  Services/       validaciones y reglas de negocio (envío, stock, checkout, estados, hash y JWT)
  Repositories/   acceso a datos con EF Core
  Models/         las 8 entidades y los enums Rol, EstadoPedido y MetodoPago
  DTOs/           entrada y salida de la API, por módulo
  Data/           AppDbContext y datos semilla
  Filters/        BusinessExceptionFilter (excepciones de negocio → ProblemDetails)
  Migrations/     generadas por EF Core
  wwwroot/        portadas de los libros
  postman/        colección de Postman
  Program.cs      inyección de dependencias, JWT, CORS, Swagger y ProblemDetails
```

## Reglas de negocio

- Envío: $99 si el subtotal es menor a $999; gratis desde $999; carrito vacío en ceros. Todo se calcula en el servidor.
- No se agregan al carrito productos inactivos, sin existencias ni cantidades mayores al stock; si el libro ya está en el carrito se suma la cantidad.
- Checkout en transacción (todo o nada): valida, calcula, crea el pedido con folio único (`AU-000001`), descuenta el stock y vacía el carrito.
- Estados: Pendiente → Pagado → Enviado → Entregado, o Cancelado. El cliente cancela solo sus pedidos Pendientes; el administrador cancela Pendientes o Pagados. Al cancelar el stock se devuelve una sola vez y un pedido cancelado no se reactiva.
- Un recurso ajeno (pedido, dirección, carrito de otro usuario) responde 404.

## Endpoints

🔒 = requiere `Authorization: Bearer <token>`.

| Método | Ruta | Acceso |
|---|---|---|
| POST | `/api/auth/registro` | Público |
| POST | `/api/auth/login` | Público |
| GET · PUT | `/api/auth/perfil` | 🔒 |
| GET | `/api/categorias` · `/api/categorias/{id}` | Público |
| POST · PUT `/{id}` · DELETE `/{id}` | `/api/categorias` | 🔒 Administrador |
| GET | `/api/productos?categoriaId=&buscar=` · `/api/productos/{id}` | Público |
| POST · PUT `/{id}` · DELETE `/{id}` | `/api/productos` | 🔒 Administrador |
| GET · POST · PUT `/{id}` · DELETE `/{id}` | `/api/direcciones` (también `GET /{id}`) | 🔒 |
| GET | `/api/carrito` | 🔒 |
| POST | `/api/carrito/items` | 🔒 |
| PUT · DELETE | `/api/carrito/items/{id}` | 🔒 |
| DELETE | `/api/carrito` (vacía el carrito) | 🔒 |
| POST · GET | `/api/pedidos` | 🔒 |
| GET | `/api/pedidos/{id}` | 🔒 (solo el dueño) |
| PUT | `/api/pedidos/{id}/cancelar` | 🔒 |
| GET | `/api/admin/pedidos?estado=` | 🔒 Administrador |
| PUT | `/api/admin/pedidos/{id}/estado` | 🔒 Administrador |
| GET | `/api/admin/resumen` | 🔒 Administrador |

Los errores salen en formato ProblemDetails (`title`, `status`, `detail`). Códigos usados: 200, 201, 204, 400, 401, 403, 404, 409 y 500.

## Equipo

| Integrante | GitHub | Parte del backend |
|---|---|---|
| Diego Villamar | [@diegovillamar2277-prog](https://github.com/diegovillamar2277-prog) | B4 · seguridad: JWT, TokenService, CORS, Swagger, Postman, README |
| Frida Ramos | [@fridaramos5521-cmd](https://github.com/fridaramos5521-cmd) | B2 · AppDbContext, migraciones, semilla |
| Pame Aguirre | [@pameplaglz](https://github.com/pameplaglz) | B3 · DTOs, controllers, filtro de errores |
| Rodolfo Sandoval (Roy) | [@AtomycThe](https://github.com/AtomycThe) | B1 · modelos, repositories, services y reglas de negocio |

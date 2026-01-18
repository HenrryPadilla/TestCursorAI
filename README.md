# Sistema de Gestión de Facturas

Proyecto completo con Backend .NET 8 y Frontend Angular 18 con PrimeNG para la gestión de facturas con autenticación JWT.

## Estructura del Proyecto

```
.
├── BackEnd/          # API .NET 8
│   ├── Controllers/  # Controladores (Login, Facturas)
│   ├── Data/         # Entity Framework Context
│   ├── DTOs/         # Data Transfer Objects
│   ├── Models/       # Modelos de datos
│   └── Services/     # Servicios (JWT)
│
└── FrontEnd/         # Aplicación Angular 18
    └── src/
        └── app/
            ├── components/    # Componentes (Login, Facturas)
            ├── guards/        # Guards de autenticación
            ├── interceptors/  # Interceptor JWT
            ├── models/        # Interfaces TypeScript
            └── services/      # Servicios HTTP
```

## Características

### Backend (.NET 8)
- ✅ API REST con autenticación JWT
- ✅ CRUD completo de Facturas
- ✅ Entity Framework Core con SQL Server
- ✅ Swagger UI para documentación
- ✅ CORS configurado para Angular
- ✅ Validación de datos

### Frontend (Angular 18)
- ✅ Aplicación SPA con PrimeNG
- ✅ Autenticación JWT
- ✅ CRUD completo de Facturas
- ✅ Standalone Components (Arquitectura moderna)
- ✅ Formularios reactivos
- ✅ Tablas con paginación y búsqueda
- ✅ UI moderna y responsive

## Requisitos

### Backend
- .NET 8 SDK
- SQL Server (o SQL Server LocalDB)
- Visual Studio 2022 / Visual Studio Code / Rider

### Frontend
- Node.js 18+
- npm o yarn
- Angular CLI 18+

## Instalación y Ejecución

### 1. Backend

```bash
cd BackEnd
dotnet restore
dotnet run
```

El backend estará disponible en:
- `https://localhost:5001`
- `http://localhost:5000`
- Swagger: `https://localhost:5001/swagger`

### 2. Frontend

```bash
cd FrontEnd
npm install
ng serve
```

El frontend estará disponible en:
- `http://localhost:4200`

## Credenciales por defecto

- **Usuario:** admin
- **Contraseña:** admin123

## Endpoints de la API

### Autenticación
- **POST** `/api/Login` - Iniciar sesión

### Facturas
- **GET** `/api/Facturas` - Listar todas las facturas
- **GET** `/api/Facturas/{id}` - Obtener factura por ID
- **POST** `/api/Facturas` - Crear nueva factura
- **PUT** `/api/Facturas/{id}` - Actualizar factura
- **DELETE** `/api/Facturas/{id}` - Eliminar factura

## Modelo de Factura

```json
{
  "id": 1,
  "clave": "FAC-001",
  "nombre": "Factura de ejemplo",
  "fecha": "2024-01-15T10:30:00Z"
}
```

## Tecnologías Utilizadas

### Backend
- .NET 8
- Entity Framework Core 8.0
- SQL Server
- JWT Bearer Authentication
- BCrypt.NET
- Swagger/OpenAPI

### Frontend
- Angular 18
- PrimeNG 18
- PrimeIcons
- RxJS
- TypeScript

## Configuración

### Backend - Cadena de Conexión

Editar `BackEnd/appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=FacturasDB;Trusted_Connection=true;TrustServerCertificate=true"
}
```

### Frontend - URL de la API

Editar `FrontEnd/src/app/services/auth.service.ts` y `facturas.service.ts`:

```typescript
private apiUrl = 'https://localhost:5001/api';
```

## Notas Importantes

1. **CORS**: El backend está configurado para aceptar peticiones desde `http://localhost:4200`
2. **JWT**: El token JWT expira después de 60 minutos por defecto
3. **Base de datos**: Se crea automáticamente al iniciar el backend por primera vez
4. **Usuario por defecto**: Se crea automáticamente al inicializar la base de datos

## Desarrollo

### Backend
- La base de datos se crea automáticamente usando `EnsureCreated()`
- Para usar migraciones: `dotnet ef migrations add InitialCreate`

### Frontend
- Arquitectura Standalone Components (sin módulos tradicionales)
- Interceptores y guards como funciones
- Uso de Signals opcional en futuras versiones

## Licencia

Este proyecto es de código abierto y está disponible para uso personal y comercial.

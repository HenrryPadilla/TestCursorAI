# Facturas API - Backend

API REST en .NET 8 para gestión de facturas con autenticación JWT y Entity Framework Core con SQL Server.

## Características

- ✅ Autenticación JWT
- ✅ CRUD completo de Facturas
- ✅ Entity Framework Core con SQL Server
- ✅ Swagger UI para documentación y pruebas
- ✅ CORS configurado para Angular
- ✅ Validación de datos
- ✅ Código limpio y bien estructurado

## Requisitos

- .NET 8 SDK
- SQL Server (o SQL Server LocalDB)
- Visual Studio 2022 / Visual Studio Code / Rider

## Instalación

1. Restaurar paquetes NuGet:
```bash
cd BackEnd
dotnet restore
```

2. Asegúrate de que SQL Server esté ejecutándose o configura la cadena de conexión en `appsettings.json`:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=FacturasDB;Trusted_Connection=true;TrustServerCertificate=true"
}
```

3. Ejecutar la aplicación:
```bash
dotnet run
```

La aplicación se iniciará en `https://localhost:5001` y `http://localhost:5000`

## Endpoints

### Login
**POST** `/api/Login`
- Body: `{ "username": "admin", "password": "admin123" }`
- Retorna: Token JWT

### Facturas
- **GET** `/api/Facturas` - Listar todas las facturas
- **GET** `/api/Facturas/{id}` - Obtener factura por ID
- **POST** `/api/Facturas` - Crear nueva factura
- **PUT** `/api/Facturas/{id}` - Actualizar factura
- **DELETE** `/api/Facturas/{id}` - Eliminar factura

## Credenciales por defecto

- **Usuario:** admin
- **Contraseña:** admin123

## Swagger UI

Cuando ejecutes la aplicación en modo Development, puedes acceder a Swagger UI en:
- https://localhost:5001/swagger
- http://localhost:5000/swagger

## Configuración CORS

El backend está configurado para aceptar peticiones desde `http://localhost:4200` (Angular).

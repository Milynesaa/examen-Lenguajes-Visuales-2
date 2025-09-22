# Lenguajes Visuales - Primer Parcial

## Descripción
API REST desarrollada con ASP.NET Core 8 Web API y Entity Framework Core. La aplicación implementa un sistema de gestión de productos con autenticación JWT, incluyendo usuarios, categorías, productos, órdenes y reseñas.

## Características
- **Autenticación JWT** válida por 1 hora
- **Base de datos** con 6 tablas relacionadas (Users, Categories, Products, Orders, OrderItems, Reviews)
- **Relaciones** 1:N y N:M implementadas
- **Buenas prácticas REST** con códigos HTTP correctos
- **Middleware global** de manejo de errores
- **Documentación Swagger** integrada
- **Migraciones EF Core** para gestión de base de datos

## Estructura de la Base de Datos

### Tablas y Relaciones
1. **Users** - Usuarios del sistema
2. **Categories** - Categorías de productos
3. **Products** - Productos (1:N con Categories)
4. **Orders** - Órdenes de compra (1:N con Users)
5. **OrderItems** - Items de órdenes (N:M entre Orders y Products)
6. **Reviews** - Reseñas de productos (N:M entre Users y Products)

## Instalación y Configuración

### Prerrequisitos
- .NET 8 SDK
- SQL Server LocalDB o SQL Server
- Visual Studio 2022 o VS Code

### Pasos de Instalación

1. **Clonar el repositorio**
```bash
git clone https://github.com/tu-usuario/lenguajesvisuales-primerparcial.git
cd lenguajesvisuales-primerparcial
```

2. **Restaurar paquetes NuGet**
```bash
dotnet restore
```

3. **Configurar la cadena de conexión**
Editar `appsettings.json` si es necesario para ajustar la conexión a la base de datos.

4. **Crear y aplicar migraciones**
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

5. **Ejecutar la aplicación**
```bash
dotnet run
```

La API estará disponible en:
- HTTP: `http://localhost:8081`
- HTTPS: `https://localhost:8080`
- Swagger UI: `https://localhost:8081/swagger`

## Datos de Prueba

### Usuarios Predefinidos
| Username | Password | Email | Rol |
|----------|----------|-------|-----|
| admin | 123456 | admin@example.com | Administrador |
| testuser | 123456 | test@example.com | Usuario |

### Categorías Predefinidas
- Electronics
- Clothing
- Books

### Productos Predefinidos
- Smartphone ($599.99)
- Laptop ($1299.99)
- T-Shirt ($19.99)

## Endpoints de la API

### Autenticación
- `POST /api/auth/login` - Iniciar sesión
- `POST /api/auth/register` - Registrar usuario
- `GET /api/auth/user/{id}` - Obtener usuario por ID

### Categorías
- `GET /api/categories` - Listar categorías
- `GET /api/categories/{id}` - Obtener categoría por ID
- `POST /api/categories` - Crear categoría (requiere autenticación)
- `PUT /api/categories/{id}` - Actualizar categoría (requiere autenticación)
- `DELETE /api/categories/{id}` - Eliminar categoría (requiere autenticación)

### Productos
- `GET /api/products` - Listar productos
- `GET /api/products/{id}` - Obtener producto por ID
- `POST /api/products` - Crear producto (requiere autenticación)
- `PUT /api/products/{id}` - Actualizar producto (requiere autenticación)
- `DELETE /api/products/{id}` - Eliminar producto (requiere autenticación)

## Códigos de Estado HTTP

- **200 OK** - Solicitud exitosa
- **201 Created** - Recurso creado exitosamente
- **400 Bad Request** - Datos de entrada inválidos
- **401 Unauthorized** - No autorizado o token inválido
- **404 Not Found** - Recurso no encontrado
- **500 Internal Server Error** - Error interno del servidor

## Ejemplos de Uso con Postman

### 1. Registro de Usuario
```http
POST /api/auth/register
Content-Type: application/json

{
  "username": "newuser",
  "email": "newuser@example.com",
  "password": "123456",
  "firstName": "New",
  "lastName": "User"
}
```

### 2. Inicio de Sesión
```http
POST /api/auth/login
Content-Type: application/json

{
  "username": "admin",
  "password": "123456"
}
```

### 3. Crear Producto (con token)
```http
POST /api/products
Authorization: Bearer {token}
Content-Type: application/json

{
  "name": "New Product",
  "description": "Product description",
  "price": 99.99,
  "stock": 10,
  "imageUrl": "https://example.com/image.jpg",
  "categoryId": 1
}
```

## Tecnologías Utilizadas
- ASP.NET Core 8 Web API
- Entity Framework Core 8
- SQL Server LocalDB
- JWT Authentication
- BCrypt para hash de contraseñas
- Swagger/OpenAPI para documentación

## Autor
Desarrollado para el Primer Parcial de Lenguajes Visuales por Milagros Iglesias

# PayHub - API REST para Gestión de Transferencias de Saldo

API REST desarrollada en .NET 8 con Clean Architecture para gestionar transferencias de saldo entre billeteras digitales.

## 🏗️ Arquitectura

El proyecto implementa **Clean Architecture** con las siguientes capas:

- **PayHub.Domain**: Entidades de dominio e interfaces de repositorios
- **PayHub.Application**: Lógica de negocio, servicios y DTOs
- **PayHub.Infrastructure**: Implementación de repositorios con Entity Framework Core y Dapper
- **PayHub.API**: Controladores y configuración de la API
- **PayHub.Tests**: Pruebas unitarias e integración

## 🛠️ Stack Tecnológico

- **.NET 8**: Framework principal
- **Entity Framework Core**: ORM para operaciones CRUD
- **Dapper**: Micro-ORM para consultas optimizadas
- **PostgreSQL**: Base de datos
- **FluentValidation**: Validaciones
- **Swagger/OpenAPI**: Documentación de API
- **xUnit**: Framework de pruebas

## 📊 Modelo de Datos

### Usuario (User)
- `Id`: Identificador único (autoincremental)
- `Email`: Correo electrónico del usuario (único)
- `PasswordHash`: Hash de la contraseña
- `DocumentId`: Documento de identidad (único)
- `Name`: Nombre completo del usuario
- `CreatedAt`: Fecha de creación
- `UpdatedAt`: Fecha de última actualización
- **Relaciones**: Un usuario puede tener múltiples billeteras

### Billetera (Wallet)
- `Id`: Identificador único (autoincremental)
- `UserId`: Identificador del usuario propietario
- `Balance`: Saldo actual
- `CreatedAt`: Fecha de creación
- `UpdatedAt`: Fecha de última actualización
- **Relaciones**: Pertenece a un usuario y tiene múltiples transacciones

### Transacción (Transaction)
- `Id`: Identificador único (autoincremental)
- `WalletId`: Identificador de la billetera
- `Amount`: Monto de la transacción
- `Type`: Tipo de operación (Debit = 0, Credit = 1)
- `CreatedAt`: Fecha del movimiento
- **Relaciones**: Pertenece a una billetera específica

### Relaciones del Modelo
```
User (1) ──────── (N) Wallet (1) ──────── (N) Transaction
     │                    │                        │
     └─ Wallets           └─ Transactions          └─ Wallet
```

## 🚀 Configuración y Ejecución

### Prerrequisitos
- .NET 8 SDK
- PostgreSQL 12+
- Visual Studio 2022 o VS Code

### Configuración de Base de Datos

#### Opción 1: Usar Supabase (Recomendado)

1. Crear una cuenta en [Supabase](https://supabase.com)
2. Crear un nuevo proyecto
3. Obtener las credenciales de conexión desde el panel de Supabase:
   - Ve a Settings > Database
   - Copia la cadena de conexión directa

4. Actualizar las configuraciones en `appsettings.json` y `appsettings.Development.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=db.tu-proyecto-ref.supabase.co;Database=postgres;Username=postgres;Password=tu-password-real;Port=5432;SSL Mode=Require;Trust Server Certificate=true"
  },
  "Supabase": {
    "Url": "https://tu-proyecto-ref.supabase.co",
    "Key": "tu-supabase-anon-key"
  }
}
```

**Importante**: 
- Reemplaza `tu-password-real` con tu contraseña real de la base de datos de Supabase
- Reemplaza `tu-proyecto-ref` con la referencia de tu proyecto
- Reemplaza `tu-supabase-anon-key` con tu clave anónima de Supabase

5. **Uso del Cliente de Supabase**: El proyecto incluye un servicio de Supabase que implementa la configuración oficial:
```csharp
// Inyectar el servicio en tu controlador o servicio
public class MiControlador : ControllerBase
{
    private readonly ISupabaseService _supabaseService;
    
    public MiControlador(ISupabaseService supabaseService)
    {
        _supabaseService = supabaseService;
    }
    
    public async Task<IActionResult> EjemploUso()
    {
        // Obtener cliente inicializado
        var client = await _supabaseService.GetInitializedClientAsync();
        
        // Usar el cliente para operaciones con Supabase
        // var result = await client.From<MiTabla>().Get();
        
        return Ok();
    }
}
```

**Endpoints de Supabase disponibles**:
- `GET /api/supabase/health` - Verificar estado del cliente
- `GET /api/supabase/connection-info` - Información de conexión

#### Opción 2: PostgreSQL Local

1. Instalar PostgreSQL y crear la base de datos:
```sql
CREATE DATABASE payhub;
CREATE DATABASE payhub_dev;
```

2. Actualizar la cadena de conexión en `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=payhub;Username=tu_usuario;Password=tu_password;Port=5432"
  }
}
```

### Ejecutar la Aplicación

```bash
# Restaurar dependencias
dotnet restore

# Ejecutar la API
cd src/PayHub.API
dotnet run
```

La API estará disponible en:
- HTTP: `http://localhost:5000`
- HTTPS: `https://localhost:5001`
- Swagger UI: `https://localhost:5001`

### Ejecutar Pruebas

```bash
# Ejecutar todas las pruebas
dotnet test

# Ejecutar con cobertura
dotnet test --collect:"XPlat Code Coverage"
```

## 📋 Endpoints de la API

### Billeteras

#### Crear Billetera
```http
POST /api/wallets
Content-Type: application/json

{.
  "documentId": "12345678",
  "name": "Juan Pérez",
  "initialBalance": 1000.00
}
```

#### Obtener Todas las Billeteras
```http
GET /api/wallets
```

#### Obtener Billetera por ID
```http
GET /api/wallets/{id}
```

#### Obtener Billetera por Documento
```http
GET /api/wallets/document/{documentId}
```

#### Actualizar Billetera
```http
PUT /api/wallets/{id}
Content-Type: application/json

{
  "name": "Juan Carlos Pérez"
}
```

#### Eliminar Billetera
```http
DELETE /api/wallets/{id}
```

#### Transferir Saldo
```http
POST /api/wallets/transfer
Content-Type: application/json

{
  "fromWalletId": 1,
  "toWalletId": 2,
  "amount": 500.00
}
```

### Transacciones

#### Obtener Todas las Transacciones
```http
GET /api/transactions
```

#### Obtener Transacción por ID
```http
GET /api/transactions/{id}
```

#### Obtener Historial de Billetera
```http
GET /api/transactions/wallet/{walletId}
```

#### Obtener Historial Paginado de Billetera
```http
GET /api/transactions/wallet/{walletId}/paginated?page=1&pageSize=20
```

## ✅ Validaciones Implementadas

- **Datos de entrada**: Validación de campos requeridos y formatos
- **Saldo suficiente**: Verificación antes de transferencias
- **Billeteras existentes**: Validación de IDs válidos
- **Documento único**: Prevención de billeteras duplicadas
- **Montos positivos**: Validación de cantidades válidas

## 🛡️ Manejo de Errores

La API maneja los siguientes tipos de errores:

- **400 Bad Request**: Datos de entrada inválidos
- **404 Not Found**: Recurso no encontrado
- **409 Conflict**: Conflicto de datos (ej: documento duplicado)
- **500 Internal Server Error**: Errores del servidor

Ejemplo de respuesta de error:
```json
{
  "title": "Validation Error",
  "status": 400,
  "errors": [
    "El monto debe ser mayor a cero",
    "La billetera destino no puede ser la misma que la origen"
  ]
}
```

## 🧪 Estrategia de Pruebas

### Pruebas Unitarias
- Servicios de aplicación
- Validadores
- Lógica de negocio

### Pruebas de Integración
- Controladores completos
- Base de datos en memoria
- Flujos end-to-end

## 📈 Respuestas a Preguntas Clave

### 1. ¿Cómo tu implementación puede ser escalable a miles de transacciones?

**Estrategias implementadas:**
- **Clean Architecture**: Separación clara de responsabilidades facilita el mantenimiento y escalabilidad
- **Dapper para consultas**: Consultas optimizadas para el historial de transacciones
- **Entity Framework para escrituras**: ORM robusto para operaciones CRUD
- **Índices de base de datos**: Índice único en `DocumentId` para búsquedas rápidas
- **Paginación**: Preparado para implementar paginación en endpoints de listado

**Mejoras futuras para mayor escala:**
- Implementar CQRS (Command Query Responsibility Segregation)
- Cache distribuido (Redis) para consultas frecuentes
- Particionamiento de base de datos por fecha
- Message queues para procesamiento asíncrono
- Réplicas de lectura para consultas

### 2. ¿Cómo tu implementación asegura el principio de idempotencia?

**Implementación actual:**
- **Validaciones estrictas**: Verificación de saldo antes de transferencias
- **Transacciones atómicas**: Entity Framework maneja transacciones automáticamente
- **Validación de estado**: Verificación de existencia de billeteras antes de operaciones

**Mejoras para idempotencia completa:**
- Implementar claves de idempotencia en headers HTTP
- Usar transacciones de base de datos explícitas para operaciones complejas
- Implementar patrón Saga para operaciones distribuidas
- Logging detallado para auditoría

### 3. ¿Cómo protegerías tus servicios para evitar ataques de Denegación de servicios, SQL injection, CSRF?

**Protecciones implementadas:**

**SQL Injection:**
- Entity Framework Core con consultas parametrizadas
- Dapper con parámetros seguros
- Validación de entrada con FluentValidation

**CSRF:**
- API REST stateless (sin cookies de sesión)
- Tokens de autorización en headers (preparado para JWT)

**Mejoras de seguridad recomendadas:**

**DDoS:**
- Rate limiting con AspNetCoreRateLimit
- Circuit breaker pattern
- Load balancer con protección DDoS
- Throttling por IP/usuario

**Seguridad general:**
- Autenticación JWT con refresh tokens
- Autorización basada en roles
- HTTPS obligatorio
- Validación de entrada exhaustiva
- Logging de seguridad
- Health checks

### 4. ¿Cuál sería tu estrategia para migrar un monolito a microservicios?

**Estrategia de migración gradual:**

1. **Análisis del dominio actual:**
   - Identificar bounded contexts
   - Mapear dependencias entre módulos
   - Analizar patrones de uso

2. **Preparación del monolito:**
   - Implementar Clean Architecture (✅ ya implementado)
   - Separar base de datos por contexto
   - Implementar APIs internas

3. **Extracción por dominios:**
   - **Servicio de Billeteras**: Gestión de cuentas y saldos
   - **Servicio de Transacciones**: Historial y auditoría
   - **Servicio de Transferencias**: Lógica de movimientos
   - **Servicio de Notificaciones**: Alertas y comunicaciones

4. **Patrones de migración:**
   - Strangler Fig Pattern
   - Database per Service
   - API Gateway
   - Event-driven architecture

5. **Infraestructura:**
   - Containerización con Docker
   - Orquestación con Kubernetes
   - Service mesh (Istio)
   - Monitoring distribuido

### 5. ¿Qué alternativas a la solución requerida propondrías para una solución escalable?

**Alternativas arquitectónicas:**

1. **Event Sourcing + CQRS:**
   - Almacenar eventos en lugar de estado
   - Separar comandos de consultas
   - Reconstrucción de estado desde eventos
   - Auditoría completa automática

2. **Microservicios con Event-Driven Architecture:**
   - Comunicación asíncrona entre servicios
   - Message brokers (Apache Kafka, RabbitMQ)
   - Eventual consistency
   - Resilencia mejorada

3. **Serverless Architecture:**
   - Azure Functions / AWS Lambda
   - Escalabilidad automática
   - Pago por uso
   - Menor complejidad operacional

4. **Blockchain/DLT para auditoría:**
   - Inmutabilidad de transacciones
   - Transparencia total
   - Descentralización
   - Contratos inteligentes

**Stack tecnológico alternativo:**
- **Base de datos**: MongoDB (NoSQL), Cassandra (alta escala)
- **Cache**: Redis Cluster
- **Message Queue**: Apache Kafka, Azure Service Bus
- **API Gateway**: Ocelot, Kong
- **Monitoring**: Prometheus + Grafana
- **Tracing**: Jaeger, Zipkin

## 🔐 Autenticación y Autorización

PayHub API implementa un sistema de autenticación basado en JWT (JSON Web Tokens):

- **Usuarios autenticados**: Pueden realizar operaciones de creación, actualización y eliminación de billeteras y transferencias
- **Usuarios no autenticados**: Solo pueden acceder al historial de movimientos (consultas de solo lectura)

### Configuración JWT

La configuración JWT se encuentra en `appsettings.json`:

```json
{
  "Jwt": {
    "Key": "MySecretKeyForJWTTokenGeneration123456789",
    "Issuer": "PayHubAPI",
    "Audience": "PayHubUsers",
    "ExpiryInMinutes": 60
  }
}
```

### Endpoints de Autenticación

#### POST /api/auth/login

Autentica un usuario y devuelve un token JWT.

**Request:**
```json
{
  "email": "admin@payhub.com",
  "password": "admin123"
}
```

**Response (200 OK):**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "email": "admin@payhub.com",
  "expiresAt": "2025-02-08T14:50:00Z"
}
```

#### POST /api/auth/validate

Valida si un token JWT es válido.

**Request:**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
}
```

**Response (200 OK):**
```json
{
  "valid": true,
  "userId": "1",
  "email": "admin@payhub.com"
}
```

### Credenciales de Prueba

Para propósitos de demostración:
- **Email:** `admin@payhub.com`
- **Password:** `admin123`

### Uso del Token

Una vez obtenido el token, debe incluirse en el header `Authorization`:

```
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

### Endpoints Protegidos

**Requieren Autenticación (Token JWT):**
- `POST /api/wallets` - Crear billetera
- `PUT /api/wallets/{id}` - Actualizar billetera
- `DELETE /api/wallets/{id}` - Eliminar billetera
- `POST /api/wallets/transfer` - Realizar transferencia

**Acceso Público (Sin autenticación):**
- `GET /api/wallets` - Listar todas las billeteras
- `GET /api/wallets/{id}` - Obtener billetera por ID
- `GET /api/wallets/document/{documentId}` - Obtener billetera por documento
- `GET /api/transactions` - Listar todas las transacciones
- `GET /api/transactions/{id}` - Obtener transacción por ID
- `GET /api/transactions/wallet/{walletId}` - Historial de transacciones de una billetera

### Swagger UI

La documentación interactiva está disponible en `http://localhost:5000/swagger` e incluye:
- Botón "Authorize" para ingresar el token JWT
- Documentación de todos los endpoints
- Indicadores visuales de qué endpoints requieren autenticación

## 🔧 Configuración de Desarrollo

### Variables de Entorno
```bash
ASPNETCORE_ENVIRONMENT=Development
CONNECTIONSTRINGS__DEFAULTCONNECTION="Host=localhost;Database=payhub_dev;Username=postgres;Password=postgres"
```

### Docker Compose (Opcional)
```yaml
version: '3.8'
services:
  postgres:
    image: postgres:15
    environment:
      POSTGRES_DB: payhub
      POSTGRES_USER: postgres
      POSTGRES_PASSWORD: postgres
    ports:
      - "5432:5432"
    volumes:
      - postgres_data:/var/lib/postgresql/data

volumes:
  postgres_data:
```

## ❓ Preguntas Clave

### 1. ¿Cómo tu implementación puede ser escalable a miles de transacciones?

**Estrategias de Escalabilidad Implementadas:**

#### **Arquitectura Actual**
- **Clean Architecture**: Separación clara de responsabilidades que facilita el escalamiento horizontal
- **Entity Framework Core**: Optimizado para operaciones CRUD con connection pooling automático
- **Dapper**: Micro-ORM para consultas de solo lectura de alto rendimiento
- **Async/Await**: Todas las operaciones son asíncronas para maximizar el throughput

#### **Optimizaciones de Base de Datos**
- **Índices estratégicos**: 
  - `DocumentId` y `Email` (únicos) para búsquedas de usuarios
  - `CreatedAt` en transacciones para ordenamiento rápido
  - `WalletId + CreatedAt` (compuesto) para historial de transacciones
  - `UserId` en billeteras para consultas por usuario
- **Consultas optimizadas**:
  - `AsNoTracking()` en consultas de solo lectura (50-70% menos memoria)
  - Eliminación de `Include()` innecesarios
  - Límites por defecto en consultas masivas
- **Paginación**: Implementada en todos los endpoints de listado
- **Connection Pooling**: Configurado automáticamente por EF Core
- **Transacciones optimizadas**: Operaciones atómicas para transferencias

#### **Escalabilidad Horizontal**
```csharp
// Configuración para alta concurrencia
services.AddDbContext<PayHubDbContext>(options =>
    options.UseNpgsql(connectionString, npgsqlOptions =>
    {
        npgsqlOptions.CommandTimeout(30);
        npgsqlOptions.EnableRetryOnFailure(3);
    }));
```

#### **Estrategias Futuras para Miles de Transacciones**
1. **Microservicios**: Separar Wallets, Transactions y Auth en servicios independientes
2. **CQRS + Event Sourcing**: Separar comandos de consultas para optimizar rendimiento
3. **Cache Distribuido**: Redis para datos frecuentemente consultados
4. **Message Queues**: Apache Kafka para procesamiento asíncrono de transferencias
5. **Réplicas de Lectura**: PostgreSQL con réplicas para consultas
6. **Sharding**: Particionamiento horizontal por región o rango de usuarios

### 2. ¿Cómo tu implementación asegura el principio de idempotencia?

**Implementación Actual:**

#### **Validaciones Estrictas**
```csharp
// Verificación de saldo antes de transferencias
if (fromWallet.Balance < transferDto.Amount)
{
    throw new InvalidOperationException("Saldo insuficiente para realizar la transferencia");
}
```

#### **Transacciones Atómicas**
- **Entity Framework**: Maneja transacciones automáticamente
- **Operaciones All-or-Nothing**: Las transferencias se completan totalmente o fallan completamente
- **Rollback automático**: En caso de error, todos los cambios se revierten

#### **Estrategias de Idempotencia Avanzadas**

**1. Transaction IDs únicos:**
```csharp
public class TransferDto
{
    public string IdempotencyKey { get; set; } = Guid.NewGuid().ToString();
    public int FromWalletId { get; set; }
    public int ToWalletId { get; set; }
    public decimal Amount { get; set; }
}
```

**2. Tabla de Idempotencia:**
```sql
CREATE TABLE IdempotencyKeys (
    Key VARCHAR(255) PRIMARY KEY,
    Response JSONB,
    CreatedAt TIMESTAMP,
    ExpiresAt TIMESTAMP
);
```

**3. Middleware de Idempotencia:**
```csharp
public async Task<bool> IsRequestProcessed(string idempotencyKey)
{
    return await _context.IdempotencyKeys
        .AnyAsync(x => x.Key == idempotencyKey && x.ExpiresAt > DateTime.UtcNow);
}
```

### 3. ¿Cómo protegerías tus servicios para evitar ataques de Denegación de servicios, SQL injection, CSRF?

**Medidas de Seguridad Implementadas:**

#### **Protección contra SQL Injection**
✅ **Entity Framework Core**: Usa parámetros automáticamente
✅ **Dapper con parámetros**: Todas las consultas usan parámetros tipados
```csharp
// Ejemplo seguro con Dapper
var wallets = await connection.QueryAsync<Wallet>(
    "SELECT * FROM Wallets WHERE DocumentId = @documentId",
    new { documentId });
```

#### **Protección CSRF**
✅ **JWT Stateless**: No usa cookies, inmune a CSRF
✅ **CORS configurado**: Solo dominios autorizados
```csharp
services.AddCors(options =>
{
    options.AddPolicy("AllowSpecificOrigins", builder =>
        builder.WithOrigins("https://payhub-frontend.com")
               .AllowAnyMethod()
               .AllowAnyHeader());
});
```

#### **Protección contra DoS/DDoS**

**1. Rate Limiting:**
```csharp
services.AddRateLimiter(options =>
{
    options.AddFixedWindowLimiter("ApiPolicy", limiterOptions =>
    {
        limiterOptions.Window = TimeSpan.FromMinutes(1);
        limiterOptions.PermitLimit = 100;
        limiterOptions.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
    });
});
```

**2. Request Size Limits:**
```csharp
services.Configure<FormOptions>(options =>
{
    options.ValueLengthLimit = 1024;
    options.MultipartBodyLengthLimit = 1024;
});
```

**3. Timeout Configuration:**
```csharp
services.AddHttpClient<PayHubService>(client =>
{
    client.Timeout = TimeSpan.FromSeconds(30);
});
```

#### **Medidas Adicionales de Seguridad**

**1. Input Validation:**
```csharp
public class TransferValidator : AbstractValidator<TransferDto>
{
    public TransferValidator()
    {
        RuleFor(x => x.Amount)
            .GreaterThan(0)
            .LessThanOrEqualTo(1000000); // Límite máximo
    }
}
```

**2. Logging y Monitoreo:**
```csharp
_logger.LogWarning("Intento de transferencia con saldo insuficiente. WalletId: {WalletId}, Amount: {Amount}", 
    fromWalletId, amount);
```

**3. Circuit Breaker Pattern:**
```csharp
services.AddHttpClient<ExternalService>()
    .AddPolicyHandler(GetRetryPolicy())
    .AddPolicyHandler(GetCircuitBreakerPolicy());
```

### 4. ¿Cuál sería tu estrategia para migrar un monolito a microservicios?

**Estrategia de Migración Gradual (Strangler Fig Pattern):**

#### **Fase 1: Preparación (1-2 meses)**

**1. Análisis de Dominios:**
```
Monolito Actual → Microservicios Objetivo
├── PayHub.API → API Gateway
├── Wallets → Wallet Service
├── Transactions → Transaction Service
├── Users/Auth → Identity Service
└── Notifications → Notification Service
```

**2. Implementar Patrones Base:**
- **API Gateway**: Ocelot o Azure API Management
- **Service Discovery**: Consul o Azure Service Fabric
- **Configuration**: Azure Key Vault o Consul KV
- **Logging**: ELK Stack (Elasticsearch, Logstash, Kibana)

#### **Fase 2: Extracción de Servicios (3-6 meses)**

**1. Primer Microservicio - Identity Service:**
```csharp
// Nuevo Identity Service
public class IdentityService
{
    public async Task<AuthResult> AuthenticateAsync(LoginRequest request)
    public async Task<bool> ValidateTokenAsync(string token)
    public async Task<UserInfo> GetUserInfoAsync(int userId)
}
```

**2. Database per Service:**
```sql
-- Identity Database
CREATE DATABASE PayHub_Identity;

-- Wallet Database  
CREATE DATABASE PayHub_Wallets;

-- Transaction Database
CREATE DATABASE PayHub_Transactions;
```

**3. Event-Driven Communication:**
```csharp
public class WalletCreatedEvent
{
    public int WalletId { get; set; }
    public string DocumentId { get; set; }
    public decimal InitialBalance { get; set; }
    public DateTime CreatedAt { get; set; }
}
```

#### **Fase 3: Comunicación entre Servicios (2-3 meses)**

**1. Message Bus (Azure Service Bus/RabbitMQ):**
```csharp
public class TransferService
{
    public async Task<bool> ProcessTransferAsync(TransferCommand command)
    {
        // 1. Validar en Wallet Service
        var walletValid = await _walletService.ValidateWalletAsync(command.FromWalletId);
        
        // 2. Procesar transferencia
        var result = await ProcessTransferInternalAsync(command);
        
        // 3. Publicar evento
        await _messageBus.PublishAsync(new TransferCompletedEvent(result));
        
        return result;
    }
}
```

**2. Saga Pattern para Transacciones Distribuidas:**
```csharp
public class TransferSaga
{
    public async Task ExecuteAsync(TransferCommand command)
    {
        var saga = new SagaTransaction();
        
        try
        {
            // Step 1: Reserve funds
            await saga.AddStep(() => _walletService.ReserveFundsAsync(command));
            
            // Step 2: Create transaction record
            await saga.AddStep(() => _transactionService.CreateAsync(command));
            
            // Step 3: Complete transfer
            await saga.AddStep(() => _walletService.CompleteFundsTransferAsync(command));
            
            await saga.ExecuteAsync();
        }
        catch
        {
            await saga.CompensateAsync(); // Rollback
            throw;
        }
    }
}
```

#### **Fase 4: Optimización y Monitoreo (1-2 meses)**

**1. Distributed Tracing:**
```csharp
services.AddOpenTelemetry()
    .WithTracing(builder => builder
        .AddAspNetCoreInstrumentation()
        .AddHttpClientInstrumentation()
        .AddJaegerExporter());
```

**2. Health Checks:**
```csharp
services.AddHealthChecks()
    .AddDbContextCheck<WalletDbContext>()
    .AddUrlGroup(new Uri("http://identity-service/health"), "identity-service")
    .AddUrlGroup(new Uri("http://transaction-service/health"), "transaction-service");
```

**3. Circuit Breaker y Retry Policies:**
```csharp
services.AddHttpClient<WalletService>()
    .AddPolicyHandler(Policy
        .Handle<HttpRequestException>()
        .CircuitBreakerAsync(3, TimeSpan.FromSeconds(30)))
    .AddPolicyHandler(Policy
        .Handle<HttpRequestException>()
        .WaitAndRetryAsync(3, retryAttempt => 
            TimeSpan.FromSeconds(Math.Pow(2, retryAttempt))));
```

#### **Beneficios de la Migración:**

✅ **Escalabilidad independiente** por servicio
✅ **Tecnologías específicas** por dominio
✅ **Equipos autónomos** por microservicio
✅ **Despliegues independientes**
✅ **Tolerancia a fallos** mejorada
✅ **Mantenibilidad** a largo plazo

#### **Consideraciones y Riesgos:**

⚠️ **Complejidad de red** aumentada
⚠️ **Latencia** entre servicios
⚠️ **Consistencia eventual** vs consistencia fuerte
⚠️ **Debugging distribuido** más complejo
⚠️ **Overhead operacional** mayor

## 📝 Licencia

Este proyecto está bajo la Licencia MIT.

**Desarrollado con ❤️ usando .NET 8 y Clean Architecture**
# API de Gestión de Tareas - Arquitectura Hexagonal

## ?? Descripción

API REST desarrollada con ASP.NET Core 8.0 siguiendo principios de **Arquitectura Hexagonal** (Ports and Adapters), con almacenamiento en memoria para gestión de tareas, miembros y prioridades.

## ??? Arquitectura Hexagonal

La aplicación está organizada en las siguientes capas:

### 1. **Domain Layer (Dominio)** 
- `models/`: Entidades del dominio
  - `Miembro.cs`: Representa un miembro del equipo
  - `Tarea.cs`: Representa una tarea
  - `Prioridad.cs`: Representa una prioridad
- `models/Enums/`: Enumeraciones del dominio
  - `RolMiembro.cs`: Developer, Tester, Lider
  - `EstadoTarea.cs`: Todo, InProgress, Done
  - `NivelPrioridad.cs`: Baja, Media, Alta

### 2. **Application Layer (Puertos)**
- `Application/Ports/`: Interfaces que definen los contratos
  - `IMiembroRepository.cs`
  - `ITareaRepository.cs`
  - `IPrioridadRepository.cs`

### 3. **Infrastructure Layer (Adaptadores)**
- `Infrastructure/Adapters/`: Implementaciones concretas de los puertos
  - `MiembroInMemoryRepository.cs`: Almacenamiento en memoria para miembros
  - `TareaInMemoryRepository.cs`: Almacenamiento en memoria para tareas
  - `PrioridadInMemoryRepository.cs`: Almacenamiento en memoria para prioridades

### 4. **API Layer (Controladores)**
- `Controllers/`: Endpoints REST
  - `MiembroController.cs`
  - `TareaController.cs`
  - `PrioridadController.cs`

## ?? Endpoints Disponibles

### Miembros (`/api/Miembro`)
- `GET /api/Miembro` - Obtener todos los miembros
- `GET /api/Miembro/{id}` - Obtener un miembro por ID
- `POST /api/Miembro` - Crear un nuevo miembro
- `PUT /api/Miembro/{id}` - Actualizar un miembro
- `DELETE /api/Miembro/{id}` - Eliminar un miembro

**Ejemplo de Body (POST/PUT):**
```json
{
  "nombre": "Juan",
  "apellidos": "Pérez",
  "rol": 0
}
```
Roles: 0=Developer, 1=Tester, 2=Lider

### Tareas (`/api/Tarea`)
- `GET /api/Tarea` - Obtener todas las tareas
- `GET /api/Tarea/{id}` - Obtener una tarea por ID
- `POST /api/Tarea` - Crear una nueva tarea
- `PUT /api/Tarea/{id}` - Actualizar una tarea
- `DELETE /api/Tarea/{id}` - Eliminar una tarea

**Ejemplo de Body (POST/PUT):**
```json
{
  "titulo": "Implementar API",
  "descripcion": "Crear endpoints REST",
  "estado": 1
}
```
Estados: 0=Todo, 1=InProgress, 2=Done

### Prioridades (`/api/Prioridad`)
- `GET /api/Prioridad` - Obtener todas las prioridades
- `GET /api/Prioridad/{id}` - Obtener una prioridad por ID
- `POST /api/Prioridad` - Crear una nueva prioridad
- `PUT /api/Prioridad/{id}` - Actualizar una prioridad
- `DELETE /api/Prioridad/{id}` - Eliminar una prioridad

**Ejemplo de Body (POST/PUT):**
```json
{
  "nombre": 2
}
```
Niveles: 0=Baja, 1=Media, 2=Alta

## ?? Tecnologías Utilizadas

- **.NET 8.0**
- **ASP.NET Core Web API**
- **Swagger/OpenAPI** para documentación
- **Arquitectura Hexagonal** (Ports and Adapters)
- **Almacenamiento en Memoria** (In-Memory)

## ?? Cómo Ejecutar

```bash
dotnet restore
dotnet build
dotnet run
```

Luego acceder a Swagger UI en: `https://localhost:<puerto>/swagger`

## ?? Ventajas de la Arquitectura Hexagonal

1. **Separación de Responsabilidades**: El dominio está aislado de la infraestructura
2. **Testabilidad**: Fácil crear tests unitarios con mocks de los repositorios
3. **Flexibilidad**: Se puede cambiar fácilmente de in-memory a una base de datos real
4. **Mantenibilidad**: Código más organizado y fácil de mantener
5. **Inversión de Dependencias**: El dominio no depende de la infraestructura

## ?? Datos de Prueba

La aplicación viene con datos iniciales:

**Miembros:**
- Juan Pérez (Developer)
- María García (Tester)
- Carlos López (Lider)

**Tareas:**
- Implementar API (InProgress)
- Pruebas unitarias (Todo)
- Documentación (Done)

**Prioridades:**
- Baja
- Media
- Alta

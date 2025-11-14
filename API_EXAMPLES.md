# Ejemplos de Peticiones API

## Miembros

### 1. Obtener todos los miembros
```http
GET https://localhost:5001/api/Miembro
```

### 2. Obtener miembro por ID
```http
GET https://localhost:5001/api/Miembro/1
```

### 3. Crear nuevo miembro
```http
POST https://localhost:5001/api/Miembro
Content-Type: application/json

{
  "nombre": "Ana",
  "apellidos": "Martínez",
  "rol": 0
}
```

### 4. Actualizar miembro
```http
PUT https://localhost:5001/api/Miembro/1
Content-Type: application/json

{
  "nombre": "Juan Carlos",
  "apellidos": "Pérez García",
  "rol": 2
}
```

### 5. Eliminar miembro
```http
DELETE https://localhost:5001/api/Miembro/1
```

---

## Tareas

### 1. Obtener todas las tareas
```http
GET https://localhost:5001/api/Tarea
```

### 2. Obtener tarea por ID
```http
GET https://localhost:5001/api/Tarea/1
```

### 3. Crear nueva tarea
```http
POST https://localhost:5001/api/Tarea
Content-Type: application/json

{
  "titulo": "Diseñar base de datos",
  "descripcion": "Crear el modelo entidad-relación para la aplicación",
  "estado": 0
}
```

### 4. Actualizar tarea
```http
PUT https://localhost:5001/api/Tarea/1
Content-Type: application/json

{
  "titulo": "Implementar API REST",
  "descripcion": "Crear endpoints REST con arquitectura hexagonal",
  "estado": 2
}
```

### 5. Eliminar tarea
```http
DELETE https://localhost:5001/api/Tarea/1
```

---

## Prioridades

### 1. Obtener todas las prioridades
```http
GET https://localhost:5001/api/Prioridad
```

### 2. Obtener prioridad por ID
```http
GET https://localhost:5001/api/Prioridad/1
```

### 3. Crear nueva prioridad
```http
POST https://localhost:5001/api/Prioridad
Content-Type: application/json

{
  "nombre": 2
}
```

### 4. Actualizar prioridad
```http
PUT https://localhost:5001/api/Prioridad/1
Content-Type: application/json

{
  "nombre": 1
}
```

### 5. Eliminar prioridad
```http
DELETE https://localhost:5001/api/Prioridad/1
```

---

## Valores de Enums

### RolMiembro
- `0` = Developer
- `1` = Tester
- `2` = Lider

### EstadoTarea
- `0` = Todo
- `1` = InProgress
- `2` = Done

### NivelPrioridad
- `0` = Baja
- `1` = Media
- `2` = Alta

---

## Usando cURL

### Ejemplo GET
```bash
curl -X GET "https://localhost:5001/api/Miembro" -k
```

### Ejemplo POST
```bash
curl -X POST "https://localhost:5001/api/Miembro" \
  -H "Content-Type: application/json" \
  -d '{"nombre":"Pedro","apellidos":"Sánchez","rol":0}' -k
```

### Ejemplo PUT
```bash
curl -X PUT "https://localhost:5001/api/Tarea/1" \
  -H "Content-Type: application/json" \
  -d '{"titulo":"Nueva tarea","descripcion":"Descripción actualizada","estado":1}' -k
```

### Ejemplo DELETE
```bash
curl -X DELETE "https://localhost:5001/api/Miembro/1" -k
```

---

## Usando PowerShell

### Ejemplo GET
```powershell
Invoke-RestMethod -Uri "https://localhost:5001/api/Miembro" -Method Get
```

### Ejemplo POST
```powershell
$body = @{
    nombre = "Luis"
    apellidos = "Fernández"
    rol = 1
} | ConvertTo-Json

Invoke-RestMethod -Uri "https://localhost:5001/api/Miembro" -Method Post -Body $body -ContentType "application/json"
```

### Ejemplo PUT
```powershell
$body = @{
    titulo = "Tarea actualizada"
    descripcion = "Nueva descripción"
    estado = 2
} | ConvertTo-Json

Invoke-RestMethod -Uri "https://localhost:5001/api/Tarea/1" -Method Put -Body $body -ContentType "application/json"
```

### Ejemplo DELETE
```powershell
Invoke-RestMethod -Uri "https://localhost:5001/api/Prioridad/1" -Method Delete
```

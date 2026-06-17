# ItesWebApi

Proyecto de ejemplo con **ASP.NET Core Web API (.NET 10)** para exponer un recurso `Categoria` siguiendo principios básicos de **REST**.

## ¿Qué es una Web API?

Una Web API es una aplicación que publica funcionalidades por HTTP para que otros clientes (frontend, apps móviles, otros servicios) puedan consumir datos u operaciones.

En este proyecto:
- Se usa ASP.NET Core con controladores (`AddControllers`).
- Se exponen endpoints bajo la ruta base `api/Categoria`.
- Se habilita documentación OpenAPI/Swagger en entorno de desarrollo.

## Conceptos básicos de REST

REST (Representational State Transfer) es un estilo arquitectónico para diseñar APIs HTTP.

Principios básicos aplicados:
- **Recursos**: entidades del dominio, aquí `Categoria`.
- **Rutas claras**: `api/Categoria` y `api/Categoria/{id}`.
- **Verbos HTTP**:
  - `GET`: consultar
  - `POST`: crear
  - `PUT`: actualizar
  - `DELETE`: eliminar
- **Códigos de estado HTTP**:
  - `200 OK` éxito
  - `201 Created` recurso creado
  - `400 Bad Request` solicitud inválida
  - `404 Not Found` recurso no encontrado
  - `500 Internal Server Error` error interno

## Modelo principal

`Categoria` contiene:
- `Id` (int)
- `Nombre` (string)
- `Activo` (bool)

## Endpoints disponibles

Base URL local (ejemplo): `https://localhost:7268`

### 1) Obtener categorías activas
**GET** `/api/Categoria`

### 2) Obtener categoría por id
**GET** `/api/Categoria/{id}`

### 3) Crear categoría
**POST** `/api/Categoria`

Body JSON de ejemplo:

```json
{
  "id": 5,
  "nombre": "Hogar",
  "activo": true
}
```

### 4) Actualizar categoría por id
**PUT** `/api/Categoria/{id}`

Body JSON de ejemplo:

```json
{
  "id": 2,
  "nombre": "Tecnología",
  "activo": true
}
```

### 5) Eliminar categoría por id
**DELETE** `/api/Categoria/{id}`

## Cómo ejecutar el proyecto

1. Restaurar paquetes y compilar:
   - `dotnet restore`
   - `dotnet build`
2. Ejecutar la API:
   - `dotnet run --project ItesWebApi/ItesWebApi.csproj`
3. Abrir Swagger UI (en desarrollo):
   - `https://localhost:<puerto>/swagger`

> Nota: el endpoint OpenAPI se expone en `/openapi/v1.json`.

## Buenas prácticas REST recomendadas (siguientes pasos)

- Validar modelos de entrada con Data Annotations.
- Evitar listas en memoria y usar una base de datos.
- Manejar errores con un formato consistente.
- Versionar la API cuando evolucione (`v1`, `v2`, etc.).
- Proteger endpoints con autenticación/autorización cuando aplique.

# Proyectum

## Instalación

```bash
dotnet restore
```

## MongoDB

```bash
mongosh < products.js
```

## Ejecutar

```bash
dotnet run --project Proyectum.Web
```

## Tests

```bash
dotnet test
```

## Configuración

```json
{
  "MongoDB": {
    "ConnectionString": "mongodb://localhost:27017",
    "DatabaseName": "proyectum"
  }
}
```

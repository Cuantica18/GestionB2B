# GestionB2B

## Descripción del proyecto

GestionB2B es un sistema web desarrollado para gestionar las operaciones y cobros de una empresa de servicios aduaneros que trabaja con clientes corporativos bajo el modelo de negocio B2B (Business to Business).

El sistema permite administrar clientes, operaciones, conceptos de cobro, deudas y pagos, además de generar reportes y notificaciones en tiempo real.

## Tecnologías utilizadas

- C#
- ASP.NET Core MVC
- .NET 10
- SQL Server
- ADO.NET
- HTML, CSS y JavaScript
- Bootstrap
- API REST y Swagger
- gRPC
- SignalR
- Git y GitHub

## Requisitos funcionales implementados

| Código | Funcionalidad |
|---|---|
| RF01 | Gestión de clientes corporativos |
| RF02 | Gestión de operaciones aduaneras |
| RF03 | Gestión de conceptos de cobro |
| RF04 | Registro de deudas individuales |
| RF05 | Generación de cargos masivos mensuales |
| RF06 | Listado y consulta de deudas |
| RF07 | Liquidación total de deudas seleccionadas |
| RF08 | Control de concurrencia en los pagos |
| RF09 | Reporte de caja por fechas |
| RF10 | Estado de cuenta por RUC |
| RF11 | API REST y documentación con Swagger |
| RF12 | Servicio gRPC de consulta financiera |
| RF13 | Notificaciones en tiempo real mediante SignalR |
| RF14 | Concurrencia de múltiples solicitudes |

El RF15, correspondiente al despliegue en Azure, queda como opcional.

## Requisitos para ejecutar el proyecto

- Visual Studio con soporte para .NET 10.
- SDK de .NET 10.
- SQL Server 2019 o posterior.
- SQL Server Management Studio (SSMS).

## Instalación y ejecución

### 1. Clonar el repositorio

```bash
git clone https://github.com/Cuantica18/GestionB2B.git
```

### 2. Configurar la base de datos

Abrir SQL Server Management Studio y localizar el siguiente archivo del proyecto:

`GestionB2B/Database/BD_GestionB2B_Final.sql`

Ejecutar el script en una instancia donde todavía no exista la base de datos BD_GestionB2B_Final.

El script contiene las seis tablas, sus relaciones, restricciones y procedimientos almacenados. No incluye los registros utilizados durante las pruebas.

Los scripts RF02 y RF04 se conservan como historial de las modificaciones realizadas y no necesitan ejecutarse nuevamente después del script completo.

### 3. Configurar la conexión

Abrir el archivo `appsettings.json` y adaptar la cadena de conexión existente a la instancia local de SQL Server.

No publicar credenciales personales en el repositorio.

### 4. Ejecutar la aplicación

Abrir el proyecto en Visual Studio, restaurar las dependencias de NuGet, compilar y ejecutar utilizando el perfil HTTPS.

En el entorno de desarrollo utilizado, la aplicación se ejecuta en:

- Aplicación: https://localhost:7038/
- Swagger: https://localhost:7038/swagger

## Pruebas realizadas

- Registro y actualización de clientes y operaciones.
- Registro de deudas individuales.
- Generación de cargos masivos y prevención de duplicados en ejecuciones consecutivas.
- Liquidación de deudas y protección contra pagos duplicados.
- Generación de reportes.
- Consumo de servicios REST y gRPC.
- Notificaciones en tiempo real mediante SignalR.
- Dos pruebas de 12 solicitudes en paralelo, obteniendo 24 respuestas HTTP 200.

La documentación de concurrencia se encuentra en:

`GestionB2B/Documentacion/RF14_PruebasConcurrencia.md`

Las pruebas se realizaron en un entorno local de desarrollo. El script de instalación fue revisado y analizado sintácticamente, pero no se comprobó su instalación desde cero en otra instancia.

## Proyecto académico

Proyecto desarrollado en equipo para aplicar los conocimientos adquiridos en el curso de Desarrollo de Servicios Web I.

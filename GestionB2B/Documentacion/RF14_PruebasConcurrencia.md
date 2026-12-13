# RF14 - Concurrencia de múltiples usuarios

## Objetivo

Comprobar que el sistema GestionB2B pueda atender múltiples solicitudes simultáneas.

## Herramientas utilizadas

- ASP.NET Core MVC.
- SQL Server.
- Windows PowerShell.
- cURL.
- API REST.

## Procedimiento

Se realizaron dos pruebas de 12 solicitudes en paralelo al endpoint GET /api/deudas.

## Resultados

| Indicador | Prueba 1 | Prueba 2 |
|---|---|---|
| Solicitudes realizadas | 12 | 12 |
| Solicitudes exitosas | 12 | 12 |
| Errores HTTP | 0 | 0 |
| Tiempo mínimo | 1.471 s | 0.133 s |
| Tiempo máximo | 1.517 s | 0.135 s |
| Porcentaje de éxito | 100 % | 100 % |

## Conclusión

El endpoint de consulta de deudas respondió correctamente a las 24 solicitudes realizadas en dos pruebas de 12 solicitudes en paralelo, superando el mínimo de 10 solicitudes concurrentes.

Los métodos asíncronos permiten atender múltiples solicitudes sin bloquear los hilos durante la espera de las operaciones de base de datos.

También se comprobó anteriormente la protección contra pagos duplicados mediante transacciones en SQL Server.

Estas pruebas se realizaron en un entorno local de desarrollo y no representan una evaluación completa de todas las operaciones del sistema bajo carga.
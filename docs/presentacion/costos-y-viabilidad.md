# Costos y viabilidad para la defensa

Estimación orientativa para explicar el MVP. Los precios son públicos, en USD, consultados el 14-12-2026; no representan una factura del servicio STOXX ni un precio contratado.

## Base de costo conocida

| Concepto | Importe de referencia | Alcance |
|---|---:|---|
| SQL Server Express 2025 | USD 0 por licencia | Edición gratuita; el equipo o servicio que lo aloja sigue teniendo costo. |
| Render, servicio web en el nivel pago más bajo | Desde USD 7/mes | Precio publicado para el plan de cómputo de menos de 1 CPU; sujeto a cambios y consumo. |
| Disco persistente Render, 1 GB | USD 0.25/mes | Referencia publicada por GB/mes. El `render.yaml` declara 1 GB. |
| Base de costo conocida | Desde USD 7.25/mes | Web + disco de 1 GB. No incluye la instancia SQL Server externa. |

Render también publica cómputo gratuito con limitaciones. El servicio del proyecto está configurado como servicio web Docker y depende de una base SQL Server externa; el plan gratuito de PostgreSQL de Render no sustituye ese motor.

## Partidas todavía por cotizar

El repositorio no identifica un proveedor ni una región para hospedar SQL Server. Antes de afirmar el costo total, cotiza el servidor SQL administrado o una máquina virtual, copias de seguridad, tráfico de red entre Render y SQL Server, impuestos y horas de operación. La cadena de conexión debe mantenerse como secreto; las reglas de red deben permitir acceso desde el servicio web y restringir el resto.

## Viabilidad

El alcance actual es razonable como MVP para un comercio pequeño: agrupa catálogo, existencias, ventas, caja, compras y reportes. SQL Server Express reduce el costo de licencia para desarrollo y cargas pequeñas, pero el entorno de producción necesita un servidor persistente, respaldos restaurables y permisos restringidos. La aplicación local y Render pueden usar el mismo proveedor SQL Server, aunque deben apuntar a bases separadas.

La decisión comercial queda condicionada a conocer el precio de la base SQL alojada y el volumen real de usuarios/operaciones. La versión no confirma pagos QR con un banco, no factura fiscalmente y no integra contabilidad externa; esos límites no deben venderse como funciones implementadas.

## Fuentes

- [Precios de Render](https://render.com/pricing): cómputo web desde USD 7/mes y discos SSD a USD 0.25/GB/mes en la página consultada.
- [Microsoft SQL Server 2025 Express](https://www.microsoft.com/en-us/download/details.aspx?id=108836): edición Express gratuita y límites de capacidad publicados por Microsoft.
- [Ediciones y capacidades de SQL Server 2025](https://learn.microsoft.com/en-us/sql/sql-server/editions-and-components-of-sql-server-2025?view=sql-server-ver17): referencia del nivel Express.\n
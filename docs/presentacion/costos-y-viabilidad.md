# Costos y viabilidad para la defensa

STOXX usa SQLite como archivo de base de datos, por lo que no necesita contratar ni administrar un servidor SQL aparte. Entity Framework Core y SQLite son componentes de software; el costo de operar el proyecto depende principalmente del alojamiento web y del almacenamiento persistente configurado en Render.

El repositorio declara un servicio web y un disco persistente de 1 GB. El cobro real depende del plan y las tarifas vigentes de Render; este documento no afirma un precio contratado ni un costo total del proyecto.

## Viabilidad

Para un MVP académico y un comercio pequeño, SQLite simplifica la instalación y reduce la operación: la aplicación crea `stoxx.db` localmente y el disco persistente de Render conserva el archivo entre reinicios. El equipo debe respaldar el archivo y verificar que el disco permanezca montado.

Si la carga crece o varios servidores necesitan escribir simultáneamente, se debe evaluar una base de datos de servidor y una estrategia de migración. STOXX tampoco confirma pagos QR con bancos, no factura fiscalmente y no integra contabilidad externa; esos límites no deben presentarse como funciones implementadas.

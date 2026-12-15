# Índice de documentación

Esta carpeta conserva los documentos existentes y señala el archivo fuente de cada tema. Los documentos de alcance, riesgos, planificación y QA incluyen estados pendientes deliberadamente; deben actualizarse con revisiones y resultados reales.

| Tema | Documento principal | Contenido |
|---|---|---|
| Visión y alcance | [Definición del proyecto](proyecto/ALCANCE_OBJETIVOS_CRITERIOS.md) | Problema, objetivo, usuarios, MVP, límites y aceptación. |
| Requisitos | [Requisitos del MVP](requisitos.md) | Requisitos funcionales/no funcionales y trazabilidad de validación. |
| Arquitectura | [Arquitectura actual](arquitectura.md) | Componentes y decisiones observables en el código. |
| Modelo de datos | [Modelo de datos](modelo-de-datos.md) | Entidades, relaciones y restricciones configuradas. |
| Planificación | [Cronograma de cierre](planificacion/CRONOGRAMA_MADUREZ.md) y [seguimiento del Gantt](gantt/seguimiento.md) | Tareas propuestas, hitos y fuente editable del equipo. |
| Diagramas | [Diagrama de datos](diagramas/modelo-de-datos.md) | Relaciones implementadas en Entity Framework Core. |
| Manuales | [Manual de usuario](../MANUAL_USUARIO.md), [instalación y ejecución](manuales/instalacion-y-ejecucion.md) | Uso por rol, configuración SQLite local y en Render, pruebas y diagnóstico. |
| Entrega Hito 5 | [Lista de entrega y estado](entrega-hito-5.md) | Evidencias de la rúbrica, pendientes de publicación y comprobaciones necesarias. |
| Demo Day | [Paquete final de entrega](entrega/README.md) | Presentación, video, subtítulos, guion, guía de tablas y el informe individual para Moodle. |
| Equipo | [Integrantes y roles](equipo/integrantes-y-roles.md), [acuerdos de trabajo](equipo/acuerdos-de-trabajo.md), [informe de Luis Miguel](equipo/aportes-individuales-luis-miguel.md) y [contribución de Heydam](equipo/aportes-individuales-heydam-matias-cespedes-hurtado.md) | El informe de Heydam documenta una prueba unitaria local; el commit no se ha publicado y no hay PR o issue atribuible verificado. |
| Calidad | [Plan de cierre](proyecto/PLAN_CIERRE_MADUREZ.md), [matriz de QA](../QA/casos-prueba/MATRIZ_PRUEBAS_MVP.md) y [E-13](../QA/evidencias/E-13-pruebas-hito5-local-2026-12-15.md) | Criterios, resultados históricos y reejecución local actual. |
| Riesgos | [Responsabilidades y riesgos](gestion/RIESGOS_Y_RESPONSABILIDADES.md) | Riesgos identificados, mitigaciones y responsables propuestos. |

## Material de presentación y fuentes

- [Documento del proyecto actualizado](proyecto/Proyecto_Programa_Unido_con_Gantt_actualizado.pdf) y [fuente original](proyecto/Proyecto_Programa_Unido_con_Gantt.pdf).
- [Presentación final](entrega/presentacion/Presentacion-STOXX-Defensa-Final.pptx), [presentación anterior](presentacion/Presentacion-actualizada-v2.pptx) y [fuente inicial](presentacion/Presentacion.pptx).
- [Costos y viabilidad para la defensa](presentacion/costos-y-viabilidad.md), con supuestos, partidas no cotizadas y fuentes de precios.
- [Gantt editable](gantt/Diagrama_Gantt_tabla.xlsx) y [exportación PNG](gantt/Diagrama_Gantt.png).

Las fuentes originales se conservan para trazabilidad. Si contradicen la aplicación implementada, consulta la nota técnica del [plan de cierre](proyecto/PLAN_CIERRE_MADUREZ.md) y el [seguimiento del Gantt](gantt/seguimiento.md).

## Guías del repositorio

- [Cómo contribuir](../CONTRIBUTING.md): flujo de ramas, comprobaciones y revisión por pull request.
- [Política de seguridad](../SECURITY.md): cómo reportar vulnerabilidades.
- [Historial de cambios](../CHANGELOG.md): cambios registrados por versión.
- [Borrador de notas v1.0.0](RELEASE_NOTES_v1.0.0.md): documento de preparación, todavía no aprobado ni publicado.

\# Pruebas del inventario (HU-06)



Fecha de prueba: 26/11/2026

Rama: feature/hu-06-inventario



| # | Caso | Resultado esperado | Resultado obtenido |

|---|---|---|---|

| 1 | Alta con datos válidos | Se guarda y aparece en la tabla | Correcto |

| 2 | Alta con código duplicado | Error, no se guarda | Correcto |

| 3 | Editar nombre y precio | Cambio visible | Correcto |

| 4 | Editar un código a uno existente | Error | Correcto |

| 5 | Baja de un producto | Desaparece de la tabla | Correcto |

| 6 | Precio negativo | Error | Correcto |

| 7 | Existencias negativas | Error | Correcto |

| 8 | Campos obligatorios vacíos | Error | Correcto |

| 9 | Búsqueda por código | Filtra correctamente | Correcto |

| 10 | Búsqueda por nombre | Filtra correctamente | Correcto |

| 11 | Cerrar y reabrir la app | Los datos persisten | Correcto |



\## Conclusión

El inventario existente cumple los criterios de aceptación: persiste después de

cerrar y reabrir la aplicación y no permite códigos duplicados. No se detectaron

defectos, por lo que no se creó un inventario nuevo ni se movió la lógica a

`ProductoService`.


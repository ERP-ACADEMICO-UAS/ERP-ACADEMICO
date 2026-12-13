# Pruebas de aceptación — ERP Académico

Este documento registra las pruebas de aceptación por historia. Cada resultado corresponde a una prueba realmente ejecutada. Los casos sin fecha ni resultado aún no se han probado.

**Tester:** Kytzia Analí Osuna Leal
**Estados posibles:** Aprobada, Fallida, Pendiente.

## 1. Clientes (Issue #18, PR #19)
**Versión probada:** commit `137e0fd` de la rama `feature/clientes`.
**Forma de prueba:** manual, ejecutando `dotnet run --project ERP.Academico.Desktop` y abriendo la ventana de Clientes mediante un cambio temporal en `MainWindow` que no se incluyó en el PR.

| ID | Caso | Pasos | Resultado esperado | Resultado obtenido | Fecha de prueba | Estado | Issue |
|---|---|---|---|---|---|---|---|
| PA-C01 | Alta de cliente | 1. Abrir Clientes 2. Escribir nombre, teléfono, correo y dirección 3. Pulsar Agregar | El cliente aparece en la tabla | El cliente apareció en la tabla | 19/11/2026 | Aprobada | |
| PA-C02 | Edición de cliente | 1. Seleccionar un cliente 2. Cambiar el teléfono 3. Pulsar Modificar | El teléfono cambia en la tabla | El teléfono cambió en la tabla | 19/11/2026 | Aprobada | |
| PA-C03 | Búsqueda | 1. Agregar un segundo cliente 2. Escribir parte de su nombre en Buscar | La tabla muestra solo los coincidentes; al borrar el texto vuelven todos | La tabla filtró correctamente y volvieron todos al borrar el texto | 19/11/2026 | Aprobada | |
| PA-C04 | Validación de nombre vacío | 1. Dejar el nombre vacío 2. Pulsar Agregar | Mensaje "El nombre es obligatorio." | Se mostró el mensaje esperado y no se guardó | 19/11/2026 | Aprobada | |
| PA-C05 | Cliente duplicado | 1. Agregar un cliente con un nombre ya existente | Mensaje "Ya existe un cliente con ese nombre o correo." | Se mostró el mensaje esperado y no se guardó | 19/11/2026 | Aprobada | |
| PA-C06 | Eliminación | 1. Seleccionar un cliente 2. Pulsar Eliminar 3. Confirmar | El cliente desaparece de la tabla | El cliente desapareció de la tabla | 19/11/2026 | Aprobada | |
| PA-C07 | Persistencia | 1. Dejar un cliente en la tabla 2. Cerrar el programa 3. Abrirlo de nuevo | El cliente sigue en la tabla | El cliente siguió en la tabla | 19/11/2026 | Aprobada | |

## 2. Módulos integrados en `main`
**Versión probada:** commit `51b8afe` de la rama `main`.
**Forma de prueba:** manual, con una base de datos nueva creada por el programa con migraciones, ejecutando `dotnet run --project ERP.Academico.Desktop`.
**Fecha de la ronda de pruebas:** 02/12/2026.

### Autenticación (HU-05)
| ID | Caso | Pasos | Resultado esperado | Resultado obtenido | Fecha de prueba | Estado | Issue |
|---|---|---|---|---|---|---|---|
| PA-A01 | Acceso con credenciales válidas | 1. Abrir el ERP 2. Escribir usuario y contraseña correctos 3. Entrar | Se abre el panel principal | Se abrió el panel principal | 02/12/2026 | Aprobada | |
| PA-A02 | Contraseña incorrecta | 1. Escribir una contraseña incorrecta | Mensaje de error y no se accede | Se mostró el error y no se accedió | 02/12/2026 | Aprobada | |
| PA-A03 | Campos vacíos | 1. Pulsar Entrar sin escribir nada | Mensaje de validación y no se accede | Se mostró el mensaje y no se accedió | 02/12/2026 | Aprobada | |
| PA-A04 | Cierre de sesión | 1. Pulsar Cerrar sesión | Regresa a la pantalla de inicio de sesión | Regresó a la pantalla de inicio de sesión | 02/12/2026 | Aprobada | |

### Administración de usuarios (HU-11)
| ID | Caso | Pasos | Resultado esperado | Resultado obtenido | Fecha de prueba | Estado | Issue |
|---|---|---|---|---|---|---|---|
| PA-U01 | Alta de usuario | 1. Abrir Usuarios 2. Crear un usuario | Aparece en la lista | El usuario apareció en la lista | 02/12/2026 | Aprobada | |
| PA-U02 | Persistencia de usuario | 1. Crear un usuario 2. Cerrar y abrir el programa | El usuario sigue en la lista | El usuario siguió en la lista | 02/12/2026 | Aprobada | |

### Inventario (HU-06)
| ID | Caso | Pasos | Resultado esperado | Resultado obtenido | Fecha de prueba | Estado | Issue |
|---|---|---|---|---|---|---|---|
| PA-I01 | Alta de producto | 1. Abrir Inventario 2. Llenar el formulario 3. Agregar | El producto aparece en la tabla | El producto apareció en la tabla | 02/12/2026 | Aprobada | |
| PA-I02 | Código duplicado | 1. Agregar un producto con un código ya existente | Mensaje de error y no se guarda | Se mostró el error y no se guardó | 02/12/2026 | Aprobada | |
| PA-I03 | Edición y eliminación | 1. Modificar un producto 2. Eliminar otro | Los cambios se reflejan en la tabla | Los cambios se reflejaron en la tabla | 02/12/2026 | Aprobada | |
| PA-I04 | Persistencia | 1. Crear un producto 2. Cerrar y abrir el programa | El producto sigue en la tabla | El producto siguió en la tabla | 02/12/2026 | Aprobada | |

### Proveedores
| ID | Caso | Pasos | Resultado esperado | Resultado obtenido | Fecha de prueba | Estado | Issue |
|---|---|---|---|---|---|---|---|
| PA-P01 | Alta de proveedor | 1. Abrir Proveedores 2. Llenar el formulario 3. Agregar | El proveedor aparece en la tabla | El proveedor apareció en la tabla | 02/12/2026 | Aprobada | |
| PA-P02 | Edición de proveedor | 1. Seleccionar un proveedor 2. Cambiar un dato 3. Modificar | El dato cambia en la tabla | El dato cambió en la tabla | 02/12/2026 | Aprobada | |
| PA-P03 | Búsqueda y eliminación | 1. Buscar por nombre 2. Eliminar un proveedor | La tabla filtra los coincidentes y el proveedor eliminado desaparece | La tabla filtró correctamente y el proveedor desapareció | 02/12/2026 | Aprobada | |
| PA-P04 | Persistencia | 1. Crear un proveedor 2. Cerrar y abrir el programa | El proveedor sigue en la tabla | El proveedor siguió en la tabla | 02/12/2026 | Aprobada | |

### Ventas (HU-08)
| ID | Caso | Pasos | Resultado esperado | Resultado obtenido | Fecha de prueba | Estado | Issue |
|---|---|---|---|---|---|---|---|
| PA-V01 | Venta correcta | 1. Anotar la existencia de un producto 2. Registrar una venta de N unidades | La venta se guarda y la existencia baja N unidades | La venta se guardó y la existencia bajó la cantidad vendida | 02/12/2026 | Aprobada | |
| PA-V02 | Stock insuficiente | 1. Vender más unidades que la existencia | Se rechaza con un mensaje y no cambia el inventario | Se rechazó con un mensaje y el inventario no cambió | 02/12/2026 | Aprobada | |
| PA-V03 | Integración con clientes (Issue #25) | 1. Registrar una venta eligiendo un cliente | La venta queda asociada al cliente | La venta quedó asociada al cliente | 02/12/2026 | Aprobada | |
| PA-V04 | Historial de ventas | 1. Registrar una venta 2. Abrir el historial de ventas | La venta aparece en el historial con sus datos | La venta apareció en el historial | 02/12/2026 | Aprobada | |
| PA-V05 | Comprobante de venta | 1. Registrar una venta 2. Abrir el comprobante | El comprobante muestra los datos de la venta | El comprobante mostró los datos de la venta | 02/12/2026 | Aprobada | |

## 3. Módulos pendientes de integrar (Compras y Reportes)
Compras (HU-07) y Reportes aún no se prueban: se agregan sus casos cuando estén en `main`.

## 4. Registro de fallas
| Issue | Descripción | Prueba relacionada | Corregida (fecha) | Revalidada (fecha) |
|---|---|---|---|---|
| — | No se detectaron fallas en la ronda de pruebas del 02/12/2026 | — | — | — |

# Requisitos del ERP Académico (HU-01)

## 1. Propósito
ERP Académico es una aplicación de escritorio para Windows, hecha con WPF, .NET, Entity Framework Core y SQLite, cuyo objetivo es **controlar el inventario de un negocio pequeño**. Permite saber en todo momento cuánto hay de cada producto, registrar las entradas por compras a proveedores y las salidas por ventas a clientes, y consultar reportes que apoyen la reposición y la toma de decisiones.

## 2. Actores
| Actor | Responsabilidad |
|---|---|
| Administrador | Configura el sistema, administra usuarios, productos y proveedores, hace ajustes de inventario y consulta todos los reportes. |
| Almacenista | Registra compras, recibe mercancía, consulta existencias y realiza conteos. |
| Vendedor | Registra ventas, administra clientes y consulta existencias. |

## 3. Alcance
**Incluye:** autenticación y roles, catálogo de productos con categorías, proveedores, clientes, compras, ventas, movimientos de inventario (kardex), ajustes, alertas de stock mínimo, reportes y respaldo de la base de datos.

**No incluye en esta versión:** facturación electrónica, manejo de impuestos desglosados, multi-sucursal, multi-moneda, código de barras con lector, sincronización en la nube, versión web o móvil.

## 4. Requisitos funcionales

### 4.1 Acceso y usuarios
| ID | Requisito | Criterio de verificación |
|---|---|---|
| RF-01 | El sistema exige usuario y contraseña para entrar. | Con credenciales incorrectas no se accede y se muestra un mensaje; con credenciales correctas se abre la ventana principal. |
| RF-02 | Si no existe ningún usuario, el primer arranque obliga a crear el administrador inicial. | Con una base nueva aparece la pantalla de configuración; al terminarla se puede iniciar sesión. |
| RF-03 | Las contraseñas se guardan cifradas con hash y sal, nunca en texto plano. | Al abrir la base SQLite el campo de contraseña contiene un hash ilegible. |
| RF-04 | El administrador puede crear, editar, activar y desactivar usuarios y asignarles un rol. | Un usuario desactivado no puede iniciar sesión; los cambios persisten al reiniciar. |
| RF-05 | Cada rol solo accede a los módulos que le corresponden. | Un Vendedor no ve Usuarios ni Ajustes de inventario. |

### 4.2 Productos e inventario
| ID | Requisito | Criterio de verificación |
|---|---|---|
| RF-06 | Se pueden crear, editar, buscar y desactivar productos con: código, nombre, categoría, unidad de medida, precio de venta, costo, existencia y existencia mínima. | El producto aparece en la tabla y persiste tras reiniciar. |
| RF-07 | El código del producto es único. | Registrar un código repetido muestra un error y no guarda. |
| RF-08 | Los productos se organizan por categoría. | Se puede filtrar la tabla de productos por categoría. |
| RF-09 | La existencia nunca puede ser negativa. | Una salida mayor que la existencia se rechaza con un mensaje claro. |
| RF-10 | Cada entrada, salida o ajuste genera un movimiento de inventario con fecha, tipo, cantidad, usuario, referencia y existencia resultante. | Tras una venta aparece un movimiento de tipo "Venta" con la cantidad correcta. |
| RF-11 | Se pueden hacer ajustes de inventario (merma, daño, conteo físico) con motivo obligatorio. | Un ajuste sin motivo se rechaza; uno válido modifica la existencia y queda en el historial. |
| RF-12 | El sistema marca los productos cuya existencia es menor o igual a su mínimo. | Un producto con existencia ≤ mínimo aparece resaltado y en la lista de alertas. |
| RF-13 | Un producto con movimientos no se elimina; se desactiva. | Al intentar eliminar un producto con historial, queda inactivo y conserva su historial. |

### 4.3 Proveedores y compras
| ID | Requisito | Criterio de verificación |
|---|---|---|
| RF-14 | Se pueden crear, editar, buscar y desactivar proveedores (nombre, teléfono, correo, dirección). | Los cambios persisten al reiniciar. |
| RF-15 | Una compra registra proveedor, fecha y uno o más productos con cantidad y costo unitario. | La compra se guarda con su detalle y su total. |
| RF-16 | Registrar una compra incrementa la existencia de cada producto comprado. | Existencia antes + cantidad comprada = existencia después. |
| RF-17 | Al registrar una compra se actualiza el costo del producto con costo promedio ponderado. | Con 10 unidades a $10 y una compra de 10 a $20, el costo queda en $15. |
| RF-18 | Una compra puede cancelarse, y la cancelación revierte la existencia. | Tras cancelar, la existencia vuelve al valor anterior y queda un movimiento inverso. |

### 4.4 Clientes y ventas
| ID | Requisito | Criterio de verificación |
|---|---|---|
| RF-19 | Se pueden crear, editar, buscar y desactivar clientes (nombre, teléfono, correo, dirección). | Los cambios persisten al reiniciar. |
| RF-20 | El nombre del cliente es obligatorio, el correo debe tener formato válido y no se permiten clientes duplicados. | Los datos inválidos o repetidos se rechazan con un mensaje. |
| RF-21 | Una venta registra fecha, cliente (opcional), usuario y uno o más productos con cantidad y precio. | La venta se guarda con su detalle y su total. |
| RF-22 | Registrar una venta descuenta la existencia de cada producto vendido. | Existencia antes − cantidad vendida = existencia después. |
| RF-23 | No se puede vender más de la existencia disponible. | La venta se rechaza y no modifica el inventario. |
| RF-24 | Una venta puede cancelarse, y la cancelación devuelve la existencia. | Tras cancelar, la existencia vuelve al valor anterior y queda un movimiento inverso. |

### 4.5 Reportes y dashboard
| ID | Requisito | Criterio de verificación |
|---|---|---|
| RF-25 | Reporte de existencias actuales por producto y categoría. | Las cantidades coinciden con las de la pantalla de productos. |
| RF-26 | Reporte de inventario valorizado (existencia × costo). | El total coincide con la suma manual de una muestra de productos. |
| RF-27 | Reporte de productos bajo el mínimo, para reposición. | Lista exactamente los productos con existencia ≤ mínimo. |
| RF-28 | Reporte de movimientos (kardex) por producto y rango de fechas. | Cada entrada y salida de prueba aparece con su existencia resultante. |
| RF-29 | Reportes de compras y de ventas por rango de fechas. | Los totales coinciden con las operaciones registradas. |
| RF-30 | Los reportes se pueden exportar a CSV. | El archivo se abre en Excel con las mismas filas que el reporte. |
| RF-31 | El dashboard muestra total de productos, valor del inventario, productos bajo el mínimo y ventas y compras del día. | Las cifras coinciden con los reportes. |

### 4.6 Respaldo
| ID | Requisito | Criterio de verificación |
|---|---|---|
| RF-32 | El administrador puede generar una copia de respaldo de la base de datos desde el sistema. | Se crea un archivo `.db` con fecha en el nombre y se puede abrir con los mismos datos. |

## 5. Requisitos no funcionales
| ID | Requisito | Verificación |
|---|---|---|
| RNF-01 | Los datos persisten en una base SQLite local mediante `ErpDbContext`. | Cerrar y abrir el sistema conserva los datos. |
| RNF-02 | Compras, ventas y ajustes son atómicos: la operación y su movimiento de inventario se guardan juntos o no se guarda nada. | Si falla el guardado a la mitad, la existencia no cambia. |
| RNF-03 | Las operaciones comunes (buscar, guardar, registrar venta) responden en menos de 2 segundos con 5,000 productos. | Prueba manual con datos de ejemplo. |
| RNF-04 | Todas las pantallas validan campos obligatorios, tipos numéricos y rangos, y muestran mensajes claros en español. | Campos vacíos, negativos o con texto inválido muestran mensaje y no guardan. |
| RNF-05 | El código se organiza en capas: Models, Data, Services y Views, y las reglas de negocio viven en Services. | Revisión en Pull Request. |
| RNF-06 | Funciona en Windows 10 y 11 con .NET instalado, sin servidor de base de datos. | Ejecución en un equipo limpio. |
| RNF-07 | Los errores inesperados se muestran con un mensaje comprensible y no cierran el sistema. | Forzar un error de base de datos muestra el mensaje y el programa sigue abierto. |
| RNF-08 | Todo cambio entra por Pull Request revisado por otro integrante. | Historial de GitHub. |

## 6. Restricciones
- Tecnología fija: C#, WPF, Entity Framework Core y SQLite.
- Equipo de varios integrantes que trabajan en ramas por historia (`feature/...`, `docs/...`).
- Las migraciones de base de datos las genera una sola persona a la vez para evitar conflictos.
- Tiempo limitado al calendario del curso.

## 7. Supuestos
- Un solo negocio y una sola sucursal usan el sistema.
- Se usa una sola computadora o una carpeta de datos compartida; no hay acceso concurrente de varias máquinas a la misma base.
- Todas las cantidades monetarias están en pesos mexicanos y los precios ya incluyen impuestos.

## 8. Trazabilidad con las historias de usuario
| Área | Requisitos |
|---|---|
| Acceso y usuarios | RF-01 a RF-05 |
| Productos e inventario | RF-06 a RF-13 |
| Proveedores y compras | RF-14 a RF-18 |
| Clientes y ventas | RF-19 a RF-24 |
| Reportes y dashboard | RF-25 a RF-31 |
| Respaldo | RF-32 |

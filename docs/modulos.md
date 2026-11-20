# Módulos y prioridades del ERP Académico (HU-02)

El sistema está pensado para el control de inventario. Los módulos se organizan alrededor de un núcleo: **Productos + Movimientos de inventario**. Las compras suman existencias, las ventas las restan, y los reportes y el dashboard leen ese núcleo.

## 1. Mapa de módulos

| # | Módulo | Entradas | Procesos | Salidas | Prioridad |
|---|---|---|---|---|---|
| 1 | Autenticación | Usuario y contraseña; datos del administrador inicial | Validar credenciales, comparar hash, crear el primer administrador, abrir sesión con rol | Sesión iniciada, acceso por rol | Alta |
| 2 | Usuarios | Nombre, usuario, contraseña, rol, estado | Alta, edición, activar y desactivar, hash de contraseña | Lista de usuarios | Alta |
| 3 | Productos | Código, nombre, categoría, unidad, precio, costo, existencia mínima | Alta, edición, búsqueda, validar código único, desactivar | Catálogo de productos con existencia | Alta |
| 4 | Inventario (movimientos y ajustes) | Producto, tipo de ajuste, cantidad, motivo | Registrar ajustes, crear movimientos, validar que la existencia no sea negativa | Kardex y existencia actualizada | Alta |
| 5 | Proveedores | Nombre, teléfono, correo, dirección | Alta, edición, búsqueda, desactivar | Catálogo de proveedores | Alta |
| 6 | Compras | Proveedor, fecha, productos, cantidades, costos | Registrar compra, sumar existencias, calcular costo promedio, cancelar | Compra registrada, movimientos de entrada | Alta |
| 7 | Clientes | Nombre, teléfono, correo, dirección | Alta, edición, búsqueda, validar datos y duplicados, desactivar | Catálogo de clientes | Media |
| 8 | Ventas | Cliente (opcional), productos, cantidades | Validar existencia, descontar existencias, calcular total, cancelar | Venta registrada, movimientos de salida | Alta |
| 9 | Reportes | Rango de fechas, producto, categoría | Consultar existencias, valorizado, bajo mínimo, kardex, compras y ventas | Reportes en pantalla y CSV | Media |
| 10 | Dashboard | Datos de inventario, compras y ventas | Calcular indicadores del día y alertas | Panel principal | Media |
| 11 | Respaldo | Ubicación del archivo de salida | Copiar la base de datos con fecha | Archivo `.db` de respaldo | Baja |

## 2. Detalle de reglas de cada módulo

**Autenticación.** Tres intentos fallidos muestran un mensaje de bloqueo temporal de 30 segundos. La sesión guarda el usuario y su rol mientras el programa está abierto.

**Usuarios.** Existen tres roles: Administrador, Almacenista y Vendedor. No se puede desactivar al último administrador activo.

**Productos.** El código es único, se guarda en mayúsculas y no se puede cambiar cuando el producto ya tiene movimientos. El precio y el costo son decimales no negativos. La existencia no se captura a mano: solo cambia por compras, ventas y ajustes.

**Inventario.** Cada movimiento guarda fecha, producto, tipo (Compra, Venta, Ajuste, Cancelación), cantidad, existencia resultante, usuario y referencia al documento. Un ajuste exige motivo.

**Compras.** Al guardar, en una sola transacción se crea la compra, se crean los movimientos de entrada, se suma la existencia y se recalcula el costo promedio ponderado. Una compra cancelada no se borra: queda marcada como cancelada y genera movimientos inversos.

**Ventas.** Al guardar, en una sola transacción se valida la existencia, se crea la venta, se crean los movimientos de salida y se resta la existencia. Si algún producto no alcanza, no se guarda nada. La cancelación devuelve la existencia.

**Reportes.** Todos los reportes se calculan desde los movimientos y los documentos registrados, nunca desde datos capturados aparte.

## 3. Dependencias

```
Autenticación ──> Usuarios ──> todos los módulos (por rol)

Productos ──> Inventario (movimientos) ──> Reportes ──> Dashboard
   │                 ▲   ▲
   │                 │   │
   ├──> Compras ─────┘   │      Proveedores ──> Compras
   └──> Ventas ──────────┘      Clientes ─────> Ventas
```

| Módulo | Depende de |
|---|---|
| Usuarios | Autenticación |
| Productos | Autenticación |
| Inventario | Productos |
| Compras | Productos, Proveedores, Inventario |
| Ventas | Productos, Clientes (opcional), Inventario |
| Reportes | Productos, Inventario, Compras, Ventas |
| Dashboard | Reportes |
| Respaldo | Autenticación |

## 4. Orden de construcción
1. Autenticación y Usuarios.
2. Productos e Inventario (movimientos): es el núcleo del que dependen los demás.
3. Proveedores y Compras.
4. Clientes y Ventas.
5. Reportes.
6. Dashboard y Respaldo.

## 5. Decisiones del proyecto

| ID | Decisión | Justificación |
|---|---|---|
| DEC-01 | La existencia de un producto solo cambia mediante un movimiento de inventario (compra, venta, ajuste o cancelación). Nunca se edita directamente. | Garantiza que la existencia siempre se pueda explicar y auditar con el kardex. |
| DEC-02 | Cada compra, venta, ajuste y cancelación se guarda en una sola transacción de base de datos junto con sus movimientos. | Evita que la existencia quede inconsistente si algo falla a mitad de la operación. |
| DEC-03 | No se permite existencia negativa. Una venta o ajuste que la deje por debajo de cero se rechaza. | Un inventario negativo oculta errores de captura y hace inútiles los reportes. |
| DEC-04 | Productos, proveedores y clientes con historial no se eliminan: se desactivan. Solo se borran físicamente si no tienen ningún movimiento ni documento. | Conserva la integridad de compras, ventas y reportes anteriores. |
| DEC-05 | Las compras y ventas no se editan. Un error se corrige cancelando el documento y registrando uno nuevo. | Mantiene un historial confiable y evita alterar el inventario sin rastro. |
| DEC-06 | El inventario se valoriza con costo promedio ponderado, recalculado en cada compra. | Es simple de implementar y refleja el costo real cuando los precios de compra cambian. |
| DEC-07 | El código de producto es único, se normaliza a mayúsculas y no cambia una vez que el producto tiene movimientos. | Evita duplicados como "ab-1" y "AB-1" y protege la trazabilidad. |
| DEC-08 | Cada producto tiene su propia existencia mínima. El sistema avisa cuando existencia ≤ mínima. | El punto de reposición varía por producto. |
| DEC-09 | Los roles son Administrador, Almacenista y Vendedor. Solo el Administrador gestiona usuarios y hace ajustes de inventario. | Separa responsabilidades y limita el riesgo de alterar el inventario. |
| DEC-10 | Las contraseñas se guardan con hash y sal, no cifradas de forma reversible. | Es la práctica mínima de seguridad; nadie, ni el administrador, puede leer una contraseña. |
| DEC-11 | La venta puede registrarse sin cliente (venta de mostrador). | Un negocio pequeño no siempre identifica al comprador. |
| DEC-12 | Los precios ya incluyen impuestos y el sistema trabaja en una sola moneda (peso mexicano). El desglose de IVA queda fuera de esta versión. | Reduce la complejidad; se puede añadir en una versión posterior. |
| DEC-13 | Los reportes se exportan a CSV, no a PDF ni a Excel nativo. | Se abre en Excel sin librerías adicionales y reduce dependencias. |
| DEC-14 | El respaldo consiste en copiar el archivo de la base de datos con la fecha en el nombre. | Es suficiente para SQLite y no requiere herramientas externas. |
| DEC-15 | Las migraciones de Entity Framework las genera una sola persona a la vez. Antes de crear una, se avisa al equipo y se hace `git pull` de `main`. | Dos migraciones en paralelo generan conflictos difíciles de resolver. |
| DEC-16 | Cada historia se trabaja en su propia rama desde `main` actualizado y entra con Pull Request revisado por otro integrante. | Evita que errores lleguen a `main` sin que otra persona los vea. |
| DEC-17 | Las reglas de negocio (validar existencia, calcular costo, crear movimientos) viven en la capa Services, no en las ventanas. | Permite reutilizarlas y probarlas sin depender de la interfaz. |

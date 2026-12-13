# Documentación técnica

## Arquitectura

El sistema utiliza una arquitectura modular de escritorio.

La interfaz se desarrolla con WPF y XAML.

Los servicios contienen la lógica de las operaciones empresariales.

Entity Framework Core administra el acceso a la base de datos SQLite.

## Organización del código

- Models: entidades del sistema.
- Services: servicios y operaciones empresariales.
- Views: ventanas de la aplicación.
- Data: contexto e inicialización de la base de datos.
- Migrations: evolución del esquema de almacenamiento.
- docs: documentación del proyecto.

## Entidades principales

| Entidad | Función |
|---|---|
| Usuario | Identidad, autenticación y rol |
| Producto | Catálogo y existencias |
| Cliente | Información de clientes |
| Proveedor | Información de proveedores |
| Venta | Encabezado de una venta |
| DetalleVenta | Productos y cantidades vendidos |
| Compra | Encabezado de una compra |
| DetalleCompra | Productos y cantidades adquiridos |

## Integridad de datos

Las ventas y compras se relacionan con sus respectivos detalles.

Las compras mantienen una relación con proveedores.

Las ventas pueden relacionarse con clientes registrados.

El código de producto y el nombre de usuario cuentan con
restricciones de unicidad.

## Transacciones

El registro de compras utiliza transacciones para guardar la compra,
sus detalles y el incremento de existencias como una operación.

El registro de ventas valida las existencias disponibles y actualiza
el inventario dentro de su operación transaccional.

## Seguridad

Las contraseñas se almacenan mediante hash PBKDF2 con salt.

La creación inicial del administrador utiliza 600000 iteraciones
y SHA-256.

El acceso a la administración de usuarios se restringe al
rol Administrador.

La base de datos es local y no constituye un sistema de
seguridad centralizado para múltiples equipos.

## Reportes

Los reportes consultan las entidades mediante Entity Framework Core.

Se utilizan consultas sin seguimiento para operaciones de lectura.

Los reportes de compras y ventas permiten seleccionar un periodo.

La exportación genera archivos CSV con codificación UTF-8.

## Control de versiones

Se utiliza Git con ramas de funcionalidades e integración.

Los cambios se revisan mediante Pull Requests.

GitHub Projects permite organizar historias, responsables,
prioridades, sprints y estados de desarrollo.

## Limitaciones

La aplicación utiliza almacenamiento local SQLite.

No implementa sincronización entre sucursales, facturación CFDI,
contabilidad completa ni cálculo de utilidad contable.

La valoración del inventario en reportes se realiza utilizando
el precio de venta registrado.

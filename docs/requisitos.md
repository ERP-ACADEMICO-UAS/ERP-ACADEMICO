# Requisitos del ERP Académico (HU-01)

> Borrador. Compáralo con las 10 historias de usuario de GitHub Projects y ajusta lo que acuerde el equipo. Los puntos marcados con (verificar) se dedujeron de los nombres de archivos del repositorio.

## 1. Propósito
ERP Académico es una aplicación de escritorio (WPF, .NET, Entity Framework Core y SQLite) que permite a un negocio pequeño controlar su inventario, registrar compras a proveedores y ventas a clientes, y consultar reportes básicos, en un solo sistema con acceso protegido por usuario y contraseña.

## 2. Actores
| Actor | Descripción |
|---|---|
| Administrador | Configura el sistema, gestiona usuarios y catálogos y consulta todos los reportes. |
| Vendedor | Registra clientes y ventas. |
| Encargado de compras / almacén | Registra proveedores y compras, y consulta existencias. |

> (verificar) Los roles reales deben coincidir con los del modelo `Usuario`.

## 3. Alcance
**Incluye:** autenticación, configuración del administrador inicial, dashboard, usuarios, productos, proveedores, compras, clientes, ventas y reportes básicos, con persistencia local en SQLite.
**No incluye (por ahora):** facturación electrónica, multi-sucursal, sincronización en la nube, versión web o móvil.

## 4. Requisitos funcionales
| ID | Requisito | Criterio de verificación |
|---|---|---|
| RF-01 | El sistema exige usuario y contraseña para entrar (LoginWindow / AuthService). | Con credenciales incorrectas no se accede; con correctas se abre la ventana principal. |
| RF-02 | Las contraseñas no se guardan en texto plano. | Al revisar la base de datos, el campo contiene un hash. |
| RF-03 | En el primer arranque, sin usuarios registrados, se configura el administrador inicial (ConfigurarAdministradorWindow). (verificar) | Con base de datos nueva aparece la pantalla de configuración y, al terminarla, se puede iniciar sesión. |
| RF-04 | Se pueden crear, editar y desactivar usuarios (UsuariosWindow / UsuarioService). | El cambio se refleja al cerrar y abrir el ERP. |
| RF-05 | Se pueden crear, editar, buscar y eliminar productos. | El producto aparece en la tabla tras reiniciar. |
| RF-06 | Cada producto tiene un código único. | Registrar un código repetido muestra error y no guarda. |
| RF-07 | Se pueden gestionar proveedores (alta, edición, eliminación). | Los cambios persisten tras reiniciar. |
| RF-08 | Registrar una compra incrementa las existencias de los productos comprados. | Existencia antes + cantidad comprada = existencia después. |
| RF-09 | Se pueden gestionar clientes (alta, edición, búsqueda, eliminación). | Los cambios persisten tras reiniciar. |
| RF-10 | Registrar una venta (Venta / DetalleVenta / VentaService) descuenta las existencias de los productos vendidos. | Existencia antes − cantidad vendida = existencia después. |
| RF-11 | No se permite vender más que la existencia disponible. | La venta se rechaza con un mensaje claro. |
| RF-12 | El dashboard muestra un resumen (ventas, compras, productos con poco stock). | Las cifras coinciden con los datos registrados. |
| RF-13 | Existen reportes básicos: ventas por periodo, compras por periodo y existencias. | Cada reporte coincide con los movimientos registrados. |

## 5. Requisitos no funcionales
| ID | Requisito | Verificación |
|---|---|---|
| RNF-01 | Los datos persisten en una base SQLite local mediante `ErpDbContext`. | Cerrar y abrir el ERP conserva los datos. |
| RNF-02 | Las operaciones comunes responden en menos de 2 s. | Prueba manual con datos de ejemplo. |
| RNF-03 | Las pantallas validan campos obligatorios y formatos. | Campos vacíos o inválidos muestran un mensaje. |
| RNF-04 | El código se organiza en capas: Models, Data, Services y Views. | Revisión en Pull Request. |
| RNF-05 | Funciona en Windows 10 u 11 con .NET instalado. | Ejecución en un equipo limpio. |
| RNF-06 | Todo cambio entra por Pull Request con revisión de otro integrante. | Historial de GitHub. |

## 6. Restricciones
- Tecnología fija: C#, WPF, Entity Framework Core y SQLite.
- Trabajo en equipo con ramas por historia (`feature/...`, `docs/...`) y migraciones coordinadas: una sola rama a la vez modifica el esquema o la migración.
- Tiempo limitado al calendario del curso.

## 7. Trazabilidad
Relacionar cada RF con su historia de usuario (HU-xx) en el Issue correspondiente.

| Requisito | Historia / Issue |
|---|---|
| RF-01, RF-02, RF-03 | _(completar)_ |
| RF-04 | _(completar)_ |
| RF-10, RF-11 | _(completar)_ |
| RF-09 | Clientes — CRUD |

\# Modelo de datos



Motor: SQLite con Entity Framework Core 10.

Archivo de base de datos (por usuario): `%LocalAppData%\\ERP-Academico-UAS\\erp\_academico.db`



\## Tablas existentes



\### Productos

| Campo | Tipo C# | Restricciones |

|---|---|---|

| Id | int | PK |

| Codigo | string | Obligatorio, máx. 30, único |

| Nombre | string | Obligatorio, máx. 150 |

| Categoria | string | Obligatorio, máx. 80 |

| Precio | decimal | Se guarda como double |

| Existencias | int | |



\### Usuarios

| Campo | Tipo C# | Restricciones |

|---|---|---|

| Id | int | PK |

| Nombre | string | Obligatorio, máx. 120 |

| NombreUsuario | string | Obligatorio, máx. 50, único |

| ContrasenaHash | (ver modelo) | Obligatorio |

| ContrasenaSalt | (ver modelo) | Obligatorio |

| Rol | string | Obligatorio, máx. 30 |

| Activo | bool | Por defecto 1 |



\### Ventas

| Campo | Tipo C# | Restricciones |

|---|---|---|

| Id | int | PK |

| Fecha | DateTime | Obligatorio |

| NombreCliente | string | Obligatorio, máx. 150 |

| Total | decimal | Se guarda como double |

| UsuarioId | int | Sin FK |


\### DetallesVenta

| Campo | Tipo C# | Restricciones |

|---|---|---|

| Id | int | PK |

| VentaId | int | FK -> Ventas.Id (eliminación en cascada), con índice |

| ProductoId | int | Con índice, sin FK definida |

| NombreProducto | string | Obligatorio, máx. 150 |

| PrecioUnitario | decimal | Se guarda como double |

| Subtotal | decimal | Se guarda como double |

| Cantidad | int | |


\## Tablas previstas

\- Proveedores (Id, Nombre, Telefono, Correo, Direccion)

\- Compras (Id, ProveedorId -> Proveedores.Id, Fecha, Total)

\- DetallesCompra (Id, CompraId -> Compras.Id, ProductoId -> Productos.Id, Cantidad, PrecioUnitario)



\## Relaciones

\- Venta 1:N DetalleVenta (FK VentaId, cascada).

\- DetalleVenta -> Producto: ProductoId es solo una referencia, no hay FK en la base.

\- Proveedor 1:N Compra, Compra 1:N DetalleCompra, Producto 1:N DetalleCompra (previstas).



\## Política de migraciones

\- Se pasa de `EnsureCreated()` a migraciones de EF Core.

\- Todo cambio de esquema se hace con `dotnet ef migrations add <Nombre>`.

\- Cada integrante borra solo su propia base local tras hacer pull de la migración inicial.

\- No se borran las bases de datos de otros integrantes.


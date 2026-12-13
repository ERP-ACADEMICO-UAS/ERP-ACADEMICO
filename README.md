# ERP Académico UAS

Sistema de planificación de recursos empresariales desarrollado como
proyecto académico de Ingeniería de Software.

## Integrantes

- Jesús Alejandro Hernández Colmenares
- Kytzia Anali Osuna Leal
- Germán Gerardo Arellanes Álvarez
- José Alexander Castillo Diarte

## Tecnologías

- C#
- .NET 10
- Windows Presentation Foundation (WPF)
- Entity Framework Core
- SQLite
- Git y GitHub
- GitHub Projects

## Módulos

- Autenticación y cierre de sesión.
- Administración de usuarios.
- Inventario.
- Clientes.
- Proveedores.
- Compras.
- Ventas.
- Historial y comprobantes de ventas.
- Reportes y exportación CSV.
- Panel principal con indicadores empresariales.

## Requisitos

- Windows.
- SDK de .NET 10.
- Git.

## Instalación

Clonar el repositorio:

    git clone https://github.com/ERP-ACADEMICO-UAS/ERP-ACADEMICO.git

Ingresar al proyecto:

    cd ERP-ACADEMICO

Restaurar dependencias:

    dotnet restore

Compilar:

    dotnet build

Ejecutar:

    dotnet run --project ERP.Academico.Desktop

En el primer inicio con una base de datos nueva, configurar la cuenta
de administrador mediante la ventana correspondiente.

La base de datos se administra mediante migraciones de Entity
Framework Core y se almacena en:

    %LocalAppData%\ERP-Academico-UAS\erp_academico.db

## Documentación

- [Requisitos](docs/requisitos.md)
- [Módulos](docs/modulos.md)
- [Modelo de datos](docs/modelo-datos.md)
- [Manual de usuario](docs/manual-usuario.md)
- [Documentación técnica](docs/documentacion-tecnica.md)
- [Pruebas de inventario](docs/pruebas-inventario.md)
- [Pruebas de aceptación](docs/pruebas-aceptacion.md)
- [Pruebas finales](docs/pruebas-finales.md)

## Alcance

El sistema permite administrar operaciones comerciales básicas
en un entorno de escritorio con almacenamiento local.

No incluye facturación fiscal CFDI, contabilidad financiera completa
ni sincronización de bases de datos entre equipos.

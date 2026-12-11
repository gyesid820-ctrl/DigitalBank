# Prueba Técnica - DigitalBank (.NET)

Este proyecto es la solución a la prueba técnica de desarrollo. Consiste en un sistema de gestión de usuarios implementado con una arquitectura por capas en .NET.

# Tecnologías Utilizadas
*   **Lenguaje:** C# (.NET Framework)
*   **Capa de Presentación:** ASP.NET Web Forms
*   **Capa de Negocios:** Windows Communication Foundation (WCF)
*   **Capa de Datos:** SQL Server (ADO.NET con Procedimientos Almacenados)

# Arquitectura del Proyecto
El proyecto está dividido en las siguientes capas:
1.  **Web (Presentación):** Formularios `crearUsuario.aspx` (Registro y Edición) y `consultaUsuarios.aspx` (Grilla con opciones de modificar/eliminar).
2.  **WCF (Negocios):** Servicio `UsuarioServices.svc` que expone los métodos `AgregarUsuario`, `ModificarUsuario`, `ConsultarUsuarios`, `ConsultarUsuarioPorId` y `EliminarUsuario`. La conexión a la base de datos se maneja desde aquí.
3.  **Base de Datos (Datos):** Script con la tabla `Usuario` y el procedimiento almacenado `sp_Usuario_CRUD` que maneja las 4 operaciones de forma centralizada.

# Requisitos Previos
*   Visual Studio 2019 o superior.
*   SQL Server (LocalDB, Express o Developer).
*   .NET Framework 4.7.2 o superior.

# Instrucciones de Instalación y Ejecución

**Paso 1: Configurar la Base de Datos**
1. Abre SQL Server Management Studio (SSMS).
2. Abre el archivo `Script_BaseDatos.sql` (incluido en este repositorio).
3. Ejecuta el script. Esto creará la base de datos, la tabla y el procedimiento almacenado necesario.

**Paso 2: Configurar la Cadena de Conexión**
1. Abre la solución en Visual Studio.
2. Ve al proyecto del **WCF** y abre el archivo `Web.config`.
3. Busca la etiqueta `<connectionStrings>` y ajusta el `Data Source` para que apunte a tu instancia local de SQL Server (por ejemplo: `Data Source=[Instancia de su equipo];Initial Catalog=DigitalBank;Integrated Security=True;`).

**Paso 3: Ejecutar el Proyecto**
1. En Visual Studio, haz clic derecho en la **Solución** -> `Configurar proyectos de inicio`.
2. Selecciona **"Proyectos de inicio múltiples"** y pon la acción "Iniciar" tanto para el proyecto Web como para el proyecto WCF.
3. Presiona `F5` para compilar y ejecutar.
4. El navegador abrirá la página principal. Puedes navegar a `usuario.aspx` para registrar y `consultaUsuarios.aspx` para ver la grilla.

# Decisiones Técnicas
*   **Manejo de errores:** El procedimiento almacenado usa `RAISERROR` para validaciones. El WCF captura las `SqlException` y las transforma en `FaultException`, las cuales son capturadas en el Front-End para mostrar mensajes amigables al usuario.
*   **Seguridad:** Uso de `SqlParameter` en todas las consultas para prevenir Inyección SQL.
*   **Estado:** La vista de edición reutiliza la vista de registro leyendo el ID por `QueryString` para mantener el código DRY (Don't Repeat Yourself).

# Decisiones técnicas

## 1. Stack y acceso a datos

Se eligió **.NET 10, C# y SQL Server 2022**, utilizando Entity Framework Core 10 como ORM.

Elegí EF Core porque permite trabajar con entidades y relaciones mediante LINQ, facilita el mantenimiento del código y permite administrar la estructura de la base de datos mediante migraciones.

Para el reporte de carga de trabajo de técnicos utilicé una consulta **T-SQL parametrizada**, mientras que el reporte de resumen por edificio se implementó con LINQ y EF Core.

Esta combinación permite aprovechar las ventajas del ORM para las operaciones habituales y utilizar SQL directamente cuando se necesita mayor control sobre una consulta específica.

## 2. Modelo de datos y relaciones

Se implementaron las siete entidades principales: Property, Unit, Tenant, Lease, Technician, MaintenanceRequest y Visit.

Se utilizaron llaves primarias y foráneas para mantener la integridad referencial. También se agregaron restricciones e índices, entre ellos:

- Email único para los inquilinos.
- Combinación de edificio y número de unidad única.
- Restricciones para evitar costos y rentas negativos.
- Precisión decimal para los importes monetarios.
- Relaciones configuradas para evitar eliminaciones que comprometan el historial.

La vigencia de un contrato se determina utilizando su fecha de inicio y fecha de finalización. Si no tiene fecha de finalización, se considera vigente mientras haya comenzado.

## 3. Organización del proyecto

Se utilizó una estructura sencilla por responsabilidades:

- **Controllers:** reciben las solicitudes HTTP y devuelven las respuestas correspondientes.
- **Services:** contienen las operaciones y reglas de negocio.
- **DTOs:** definen los datos que recibe y devuelve la API, evitando exponer directamente las entidades.
- **Data:** contiene el DbContext, las migraciones y la inicialización de datos.
- **Models:** contiene las entidades del dominio.
- **Enums:** contiene los valores definidos para estados, prioridades, especialidades y tipos de unidad.

Se eligió esta organización para mantener el código legible y facilitar su mantenimiento sin introducir capas o patrones innecesarios para el alcance de la prueba.

## 4. Reglas de negocio y manejo de errores

Las reglas de negocio se implementaron principalmente en los servicios, evitando depender únicamente de las validaciones del cliente.

Entre las validaciones implementadas se encuentran:

- Verificar que una unidad no tenga más de un contrato vigente.
- Comprobar que el inquilino tenga un contrato vigente para la unidad antes de crear una solicitud.
- Validar las transiciones permitidas entre estados.
- Impedir la asignación de técnicos inactivos.
- Evitar cerrar solicitudes que no tengan visitas registradas.
- Impedir costos negativos en las visitas.

Se utilizan códigos HTTP adecuados para comunicar errores, como 400, 404 y 409, acompañados de mensajes descriptivos.

## 5. Migraciones y datos de prueba

Se eligió el enfoque Code First de Entity Framework Core para definir el modelo de datos y versionar los cambios mediante migraciones.

El proyecto aplica las migraciones automáticamente al iniciar la API.

Para los datos iniciales se implementó un mecanismo de seed que genera los edificios, unidades, inquilinos, contratos, técnicos, solicitudes y visitas requeridos por la prueba.

La inicialización comprueba si ya existen edificios antes de insertar los datos, evitando duplicarlos al reiniciar la aplicación.

## 6. Docker y ejecución

Se utilizó Docker Compose para levantar SQL Server y la API, además de mantener un contenedor independiente de desarrollo con el SDK de .NET 10.

Se separaron los servicios:

- **db:** ejecuta SQL Server 2022 y conserva los datos mediante un volumen.
- **api:** ejecuta la versión publicada de la aplicación utilizando la imagen de ASP.NET Runtime.
- **dev:** proporciona el SDK de .NET 10 y el código del proyecto para desarrollar y ejecutar comandos.

Esta separación permite mantener un entorno de desarrollo independiente del entorno de ejecución de la API.

También se configuró Swagger UI para facilitar la exploración y prueba de los endpoints.

## 7. Transacciones

No se implementaron transacciones explícitas mediante `BeginTransactionAsync`, ya que las operaciones de escritura actuales se realizan mediante una sola llamada a `SaveChangesAsync`.

Entity Framework Core administra automáticamente una transacción para agrupar los cambios de una operación de guardado cuando el proveedor lo permite.

Si en el futuro una operación requiere varios guardados o modificaciones en distintas partes de la base de datos que deban completarse juntas, se implementaría una transacción explícita.

## 8. Uso de herramientas de IA

Se utilizó inteligencia artificial como apoyo durante el desarrollo para:

- Analizar los requerimientos y organizar las tareas de implementación.
- Consultar alternativas de diseño y resolver dudas sobre .NET, Entity Framework Core y SQL Server.
- Obtener apoyo en la implementación y revisión de código.
- Investigar errores durante la configuración de Docker y las dependencias.
- Mejorar la documentación del proyecto.

Las propuestas generadas se revisaron y ajustaron durante el desarrollo. Se verificó el funcionamiento mediante compilaciones, ejecución de contenedores y pruebas de los endpoints utilizando Swagger.

La IA se utilizó como herramienta de apoyo, no como sustituto de la validación del resultado.

## 9. ¿Qué haría diferente con más tiempo?

Con más tiempo de desarrollo incorporaría:

- Pruebas unitarias para las reglas de negocio y pruebas de integración para los endpoints.
- Manejo global de excepciones y logging estructurado.
- Transacciones explícitas en operaciones que involucren múltiples escrituras.
- Índices adicionales basados en el análisis de consultas y sus planes de ejecución.
- Una validación más robusta de la exclusividad de contratos vigentes por unidad, considerando también la concurrencia.
- Un pipeline de CI con GitHub Actions para compilar y ejecutar las pruebas automáticamente.

Estas mejoras permitirían aumentar la confiabilidad, mantenibilidad y capacidad de evolución del proyecto.
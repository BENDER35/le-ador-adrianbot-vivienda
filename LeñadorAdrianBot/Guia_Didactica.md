# Guía Didáctica del Leñador Adrian Bot

## Introducción

Esta guía le explicará paso a paso cómo utilizar el Leñador Adrian Bot para gestionar certificados de vivienda energética. La aplicación está diseñada para ser intuitiva y accesible, con soporte multi-idioma.

## Primeros Pasos

### 1. Inicio de la Aplicación

Al iniciar la aplicación, verá la ventana principal con el título "Leñador Adrian Bot - Gestor de Certificados de Vivienda Energetica". El idioma por defecto es Español.

### 2. Selección del Tipo de Trámite

En la parte superior de la aplicación, encontrará dos opciones de radio button:

- **Presencial**: Para solicitar el certificado de manera presencial en un edificio público
- **Telemático**: Para solicitar el certificado de manera electrónica desde su dispositivo

### 3. Modo Cita Previa o Trámite Directo

Debajo del modo de trámite, encontrará:

- **Cita Previa**: Para programar una cita en un edificio público de la Comunidad de Madrid
- **Trámite Directo**: Para iniciar el trámite inmediatamente sin cita previa

### 4. Selección de Tipo de Certificado

Use el combo box "Tipo de certificado" para elegir entre:
- Certificado de Eficiencia Energética
- Certificado de Consumo Energético
- Certificado de Rating Energético

### 5. Identificación

Seleccione cómo se identificará en el sistema:

- **DNI Electrónico**: Usando su DNI electrónico con lector de tarjeta
- **Clave PIN**: Usando su clave PIN personal
- **Clave Permanente**: Usando su clave permanente de la Comunidad de Madrid
- **Camarfirma**: Para certificados digitales de CámaraFirma
- **FNMT**: Para certificados digitales de FNMT (Fábrica Nacional de Moneda y Timbre)

### 6. Certificado Digital

Elija el tipo de certificado digital que utilizará para la firma telemática:
- Camarfirma
- FNMT
- DNI Electrónico
- Clave PIN
- Clave Permanente

### 7. Solicitud del Trámite

Después de completar todos los campos anteriores, haga clic en el botón "Solicitar Trámite". La aplicación mostrará un resumen de sus selecciones y procesará la solicitud.

## Soporte de Certificados Digitales

### Camarfirma

Camarfirma es una solución de firma digital española que permite firmar documentos electrónicamente. La aplicación soporta:

- Instalación y configuración automática
- Verificación del estado del certificado
- Firma de solicitudes de certificado

### FNMT

FNMT (Fábrica Nacional de Moneda y Timbre) es la autoridad certificadora oficial española. La aplicación soporta:

- Validación de certificados FNMT
- Renovación de certificados caducados
- Gestión de familias de certificados

### DNI Electrónico

Utilice su DNI electrónico para:

- Identificación segura
- Firma digital de documentos
- Acceso a trámites telemáticos

### Clave PIN y Clave Permanente

Estas son credenciales de acceso proporcionadas por la Comunidad de Madrid para la gestión de certificados:

- **Clave PIN**: Identificación personal de 4-8 dígitos
- **Clave Permanente**: Clave más segura para operaciones sensibles

## Solución de Problemas Comunes

### Si la aplicación no inicia

- Asegúrese de tener el .NET Runtime 8.0 instalado
- Verifique que tiene permisos de ejecución en el directorio de instalación
- Consulte la consola de errores para más detalles

### Si no puede seleccionar un certificado digital

- Verifique que el lector de tarjetas/DNI electrónico esté conectado
- Asegúrese de tener los controladores instalados
- Consulte la sección de ayuda dentro de la aplicación

### Problemas con la cita previa

- Verifique la conexión a internet
- Compruebe la disponibilidad de horarios en el sistema de la Comunidad de Madrid
- Asegúrese de haber seleccionado el tipo de certificado correcto

## Consejos Útiles

- Guarde siempre una copia de su solicitud confirmada
- Use el modo "Cita Previa" si necesita horarios específicos
- El modo "Trámite Directo" es más rápido para solicitudes urgentes
- Cambie el idioma en el menú si prefiere usar la aplicación en otro idioma

---

## Preguntas Frecuentes (FAQ)

**P: ¿Necesito certificado digital para usar la aplicación?**
R: No es obligatorio, pero es necesario para trámites telemáticos. Los trámites presenciales no requieren certificado digital.

**P: ¿Puedo cambiar el idioma después de iniciar la aplicación?**
R: Sí, seleccione la opción "Idioma" en el menú superior y elija el idioma deseado.

**P: ¿La aplicación funciona en Mac y Linux?**
R: La versión actual está optimizada para Windows. Estamos trabajando en versiones para macOS y Linux.

**P: ¿Qué hago si pierdo mis credenciales de acceso?**
R: Póngase en contacto con la oficina de certificados de la Comunidad de Madrid para recuperar sus credenciales.
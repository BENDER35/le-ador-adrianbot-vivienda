# Guía de Dibujo Técnico y Software para Categoría Vivienda

## Introducción al Dibujo Técnico en Arquitectura

El dibujo técnico es la base para la creación de certificados de vivienda energética y la gestión de trámites en la Comunidad de Madrid. Esta guía describe los estándares, convenciones y software necesario para profesionales de la arquitectura y técnicos certificadores.

### Propósito del Dibujo Técnico en Certificación

El dibujo técnico para certificación energética sirve para:

1. **Documentar la envolvente térmica**: Superficies, orientación, materiales
2. **Especificar sistemas**: Climatización, ventilación, iluminación
3. **Calcular superficies**: m² de pérdida, ganar solar, perderíos
4. **Verificar cumplimiento**: Normativa CTE, RITE, regulaciones locales
5. **Facilitar inspección**: Oficinas de certificación y autoridades competentes

---

## Estándares y Conventiones

### Escala y Dimensiones

| Uso | Escala Recomendada | Precisión |
|-----|-------------------|-----------|
| **Planta baja** | 1:50 o 1:100 | Medidas exactas de distribuciones |
| **Secciones** | 1:50 | Detalle de construcciones |
| **Fachadas** | 1:50 o 1:100 | Elevaciones exteriores e interiores |
| **Detalles constructivos** | 1:20 o 1:50 | Elementos específicos (ventanas, juntas) |

### Sistema de Cotas

- **Cotas principales**: Dimensiones generales de la vivienda
- **Cotas auxiliares**: Posiciones de elementos (ventanas, puertas)
- **Cotas de refuerzo**: Verificación de dimensiones críticas
- **Indicar always** la escala utilizada en el dibujo

### Simbología Estándar

| Símbolo | Significado | Norma |
|---------|-------------|-------|
| ___ | Pared continua | N-EN ISO 128 |
| — — — | Línea oculta | N-EN ISO 128 |
| . . . | Línea de proyección | N-EN ISO 128 |
| ■ | Punto de corte | N-EN ISO 128 |
| ○ | Ventana | Convenio arquitectónico |
| □ | Puerta | Convenio arquitectónico |
| ☿ | Inodoro/baño | Normas sanitarias |
| ⚡ | Punto eléctrico | Normas eléctricas |

### Capas/Tandas

Organizar el dibujo en capas para mejor visualización:

| Capa | Contenido | Color Estándar |
|------|-----------|----------------|
| **0** | Contorno general | Negro |
| **Paredes** | Elementos estructurales | Rojo |
| **Envoltorio** | Aislamiento, piel exterior | Azul |
| **Puertas** | Elementos de acceso | Magenta |
| **Ventanas** | Fachadas vidriadas | Verde |
| **Cotas** | Dimensiones | Marrón |
| **Textos** | Etiquetas y notas | Negro |
| **Cotas de nivel** | Cotas de cota cero | Cian |

---

## Software Recomendado

### Software Estrella: AutoCAD Architecture

AutoCAD Architecture es la herramienta profesional líder para dibujo arquitectónico. Incluye:

#### Ventajas Principales

- **Dibujo inteligente**: Elementos con propiedades estructurales
- **Biblioteca completa**: Muros, puertas, ventanas, escaleras, etc.
- **Generación automática de volúmenes**: Áreas, perímetros, volúmenes
- **Integración con cálculo energético**: Exportación de datos para certificadores
- **Compatibilidad DXF/DWG**: Estándar industrial para intercambio de archivos
- **Capas y tipos de línea**: Gestión organizativa del dibujo
- **Cotejo automático**: Sistemas de dimensión inteligentes

#### Flujos de Trabajo Típicos

1. **Proyecto nuevo**: Plantilla architectural.dwt con capas predefinidas
2. **Dibujo planta**: Walls tool para paredes, windows/doors para aberturas
3. **Propiedades**: Asignar grosor paredes, conductancia térmica (U-value)
4. **Cálculo áreas**: Area command para superficies envolventes
5. **Exportar**: DXF para Leñador Adrian Bot o software de certificación

### Microsoft Visio

Microsoft Visio es una herramienta de dibujo vectorial y diagramación útil para:

#### Casos de Uso en Certificación

- **Diagramas de distribución**: distribución de espacios y metros cuadrados
- **Planos esquemáticos**: Representación simplificada para trámites rápidos
- **Diagramas de flujo**: Procesos de certificación y trámites
- **Presentaciones**: Visualización no técnica para clientes

#### Limitaciones para Certificación Oficiosa

- **No es CAD técnico**: No cumple requisitos formales para certificación oficial
- **Superficies estimadas**: Menor precisión en cálculo de m² exactas
- **Compatibilidad**: Formatos de exportación limitados para software certificador
- **Recomendación**: Usar para borradores, bocetos y comunicación interna

#### Ventajas de Visio

- **Interfaz intuitiva**: Fácil aprendizaje para no técnicos
- **Integración Office**: Conexión con Word, PowerPoint, Excel
- **Plantillas arquitectónicas**: Algunas disponibles en plantillas comunidad
- **Exportación**: PDF, imagen, formato CAD limitado

### Otras Alternativas Relevantes

| Software | Tipo | Licencia | Idoneidad Certificación |
|----------|------|----------|------------------------|
| **Revit** | BIM | Pago/Subscription | Excelente, estándar industria |
| **ArchiCAD** | BIM | Pago/Subscription | Excelente, competencia directa AutoCAD |
| **SketchUp** | Modelado 3D | Freemium/Pago | Buen concepto, requiere complementos |
| **LibreCAD** | CAD 2D | Open Source (GPL) | Buena alternativa gratuita a AutoCAD |
| **QCAD** | CAD 2D | Open Source/GPL | Similar a AutoCAD 2D |
| **Sweet Home 3D** | Diseño interior | Gratis | Solo conceptual, no técnico |

---

## Guía de Descarga e Instalación de Software

### Descarga de AutoCAD Architecture

**Fuente oficial**: Autodesk website

#### Pasos de Descarga

1. **Crear cuenta Autodesk** (si no la tiene)
   - Visite account.autodesk.com
   - Regístrese con email institucional o personal
   - Verifique la cuenta mediante email

2. **Seleccionar producto**
   - Navegue a products.autodesk.com/autocad-architecture
   - Seleccione "Download free trial" o "Buy now"
   - Seleccione versión compatible (Windows o MAC)

3. **Descargar instalador**
   - Windows: archivo .exe (~500 MB)
   - MAC: archivo .dmg (~500 MB)
   - Tiempo de descarga: 5-15 minutos dependiendo conexión

4. **Instalación en Windows**
   ```
   1. Ejecutar archivo descargado
   2. Siguiente/Next en el asistente de instalación
   3. Seleccionar componentes (recomendado: todo)
   4. Seleccionar directorio de instalación (por defecto C:\Program Files\Autodesk\AutoCAD Architecture 2024)
   5. Finalizar e iniciar sesión con cuenta Autodesk
   5. Activar producto (trial 30 días o licencia completa)
   ```

#### Requisitos del Sistema

| Componente | Mínimo | Recomendado |
|------------|--------|-------------|
| **Sistema Operativo** | Windows 10 (64-bit) | Windows 11 (64-bit) |
| **Procesador** | Intel Core i5 o equivalente | Intel Core i7 o AMD equivalente |
| **RAM** | 8 GB | 16 GB o más |
| **Espacio disco** | 6 GB libres | 10 GB libres o más |
| **Tarjeta gráfica** | DirectX 11 compatible | Tarjeta dedicada 2GB VRAM |
| **Resolución pantalla** | 1920×1080 | 2560×1440 o superior |
| **Conexión internet** | Necesaria para activación | Recomendada actualizaciones |

#### Instalación en MAC

1. **Abrir archivo .dmg**
2. **Arrastar AutoCAD Architecture a Applications**
3. **Ejecutar y seguir asistente de bienvenida**
4. **Iniciar sesión con cuenta Autodesk**
5. **Seleccionar idioma y configuración inicial**

### Descarga de Microsoft Visio

**Fuente oficial**: Microsoft website

#### Pasos de Descarga

1. **Cuenta Microsoft o Office 365**
   - Visite microsoft.com/visual
   - Inicie sesión con cuenta existente o cree una
   - Visio está incluido en planes Office 365 Enterprise/Premium

2. **Seleccionar versión**
   - **Visio Plan 2**: Versión completa, instalable en PC/MAC
   - **Visio Plan 1**: Versión web + características limitadas
   - **Visio Standard 2021**: Compra única, Windows solo
   - **Visio Professional 2021**: Compra única, Windows + MAC features limited

3. **Descargar e instalar**
   - Windows: Ejecutar .exe, seguir asistente
   - MAC: Descargar desde App Store o sitio web Microsoft

#### Costo y Licencias

| Opción | Costo | Ventajas |
|--------|-------|----------|
| **Office 365 Enterprise** | Suscripción mensual | Incluye otros apps Office, actualizaciones continuas |
| **Visio Professional 2021** | Compra única ~279€ | Pago único, versión perpetua Windows |
| **Visio Standard 2021** | Compra única ~159€ | Menos características, Windows solo |
| **Prueba gratuita** | 30 días | Funcionalidad completa, tiempo limitado |

### Descarga de Alternativas Gratuitas

#### LibreCAD (Alternativa a AutoCAD)

1. **Sitio web oficial**: www.librecad.org
2. **Sistema operativo compatible**:
   - Windows 10/11 (64-bit)
   - MAC OS X 10.11+
   - Linux (distros populares)
3. **Proceso de instalación**:
   - Descargar instalador correspondiente
   - Ejecutar y seguir asistente
   - No requiere cuenta ni licencia
   - Interfaz en inglés, pero funcional completa

#### QCAD (Alternativa a AutoCAD)

1. **Sitio web oficial**: www.qcad.org
2. **Descargar versión**:
   - Windows Installer (.exe)
   - MAC DMG
   - Versión AppImage para Linux
3. **Instalación**:
   - Ejecutar descargado
   - Sin registro necesario para uso básico
   - Funcionalidad CAD 2D completa

#### SketchUp Free (Versión web)

1. **Sitio web**: www.sketchup.com/sketchup-free
2. **Cuenta necesaria**: Registro gratuito
3. **Funcionalidad**:
   - Modelado 3D básico
   - Herramientas limitadas vs versión Pro
   - Exportación a 2D limitado
   - Ideal para conceptos y presentaciones

#### Sweet Home 3D

1. **Sitio web**: www.sweethome3d.com
2. **Descarga**: Versión desktop gratuita
3. **Funcionalidad**:
   - Diseño de distribución de habitaciones
   - Arrastrar y soltar muebles
   - Ver en 3D en tiempo real
   - Exportación planos 2D

---

## Integración con Leñador Adrian Bot

### Formatos de Archivo Compatibles

La aplicación Leñador Adrian Bot puede importar/exportar los siguientes formatos:

| Formato | Extensión | Uso | Compatibilidad |
|---------|-----------|-----|----------------|
| **DXF** | .dxf | Dibujo técnico CAD | ✅ Soportado (superficies, capas) |
| **DWG** | .dwg | Dibujo AutoCAD nativo | ⚠️ Requiere conversión o licenciamiento |
| **PDF** | .pdf | Documentación y reportes | ✅ Soportado (lectura de datos) |
| **JSON** | .json | Datos estructurados | ✅ Soportado (parámetros certificación) |
| **CSV** | .csv | Datos tabulares | ✅ Soportado (superficies, consumos) |
| **IMG** | .jpg, .png | Imágenes y referencias | ✅ Soportado (fondos para dibujo) |

### Flujo de Trabajo Recomendado

1. **Crear dibujo técnico** en AutoCAD Architecture o LibreCAD
2. **Calcular superficies** usando herramientas del software
3. **Exportar datos** a formato DXF o JSON
4. **Importar a Leñador Adrian Bot** mediante el menú "Trámite → Importar datos técnicos"
5. **Generar certificado** con parámetros extraídos del dibujo
6. **Exportar reporte** en PDF/PDF para presentación oficial

### Guía Paso a Paso: Dibujo a Certificado

#### Paso 1: Medición In Situ

- **Herramientas**: Medidor láser, cinta métrica, cámara con escala
- **Datos a tomar**:
  - Dimensiones de cada habitación (largo × ancho × alto)
  - Superficie de paredes, ventanas, puertas
  - Orientación de fachadas (N, NE, E, SE, S, SW, W, NW)
  - Grosor de paredes y materiales
  - Áreas de perderíos (fachadas exteriores)

#### Paso 2: Crear Plano Técnico

```
Ejemplo de estructura de capas en AutoCAD/LibreCAD:

CAPA:0       → Contorno exterior vivienda
CAPA:Paredes → Todas las paredes exteriores e interiores
CAPA:Envolvente → Superfices de pérdida (fachadas, tejado, suelo)
CAPA:Puertas → Elementos de acceso con hoja y marco
CAPA:Ventanas → Fachadas vidriadas con tipo cristal
CAPA:Cotas → Todas las dimensiones y cotas
CAPA:Textos → Etiquetas de superficie, orientación, materiales
```

#### Paso 3: Calcular Parámetros Específicos

Usando el software o manualmente:

- **Superficie de pérdida (A_loss)**: Suma de todas las fachadas exteriores + tejado + suelo no contacto tierra
- **Superficie de ganar solar (A_ganar)**: Fachadas orientadas este-oeste-sur con ocupación horaria
- **Volumen interior (V)**: Área media × altura media
- **Coeficiente de transmitancia global (U_global)**: Promedio ponderado por superficie

#### Paso 4: Exportar Datos

Formato JSON ejemplo que puede importar Leñador Adrian Bot:

```json
{
  "superficie_util": 95.5,
  "superficie_perdida": 125.0,
  "volumen": 285.0,
  "orientacion_principal": "S",
  "cristal_simple": false,
  "puertas_exteriores": 2,
  "ventanas_exteriores": 8,
  "sistema_climatizacion": "bombap_calor",
  "potencia_contratada_kw": 4.6,
  "anyo_construccion": 2005,
  "etiqueta_actual": "D",
  "referencia_catastral": "28001-ABC-1234"
}
```

#### Paso 5: Importar y Generar Certificado

En Leñador Adrian Bot:

1. Menú: "Trámite → Importar datos técnicos"
2. Seleccionar archivo JSON/DXF generado
3. El sistema extraerá superficies y parámetros automáticamente
4. Ajustar datos faltantes en formularios interactivosen pantalla
5. Solicitar certificado con "Solicitar Trámite"
6. Generar cita previa si es necesario en edificio público

---

## Consejos Prácticos de Dibujo Técnico

### Errores Comunes a Evitar

| Error | Consecuencia | Solución |
|-------|--------------|----------|
| **No indicar escala** | Interpretación errónea | Siempre añadir escala en esquina |
| **Capas desorganizadas** | Dificultad edición | Usar sistema de capas estandarizado |
| **Faltan cotas críticas** | Superficies incorrectas | Cotas todas aperturas y elementos estructurales |
| **Simbología no estándar** | Confusión en certificación | Usar normas ISO/EN para símbolos |
| **Unidades mezcladas** (m + cm) | Cálculos erróneos | Unificar siempre a metros o cm |
| **Olvidar orientación** | Cálculo solar inexacto | Always indicar norte y orientaciones |

### Atajos y Productividad

| Atajo (AutoCAD/LibreCAD) | Función |
|--------------------------|---------|
| **LÍNEA** / L | Dibujar línea |
| **CÍRCULO** / C | Dibujar círculo |
| **RECTRÁNGULO** / REC | Dibujar rectángulo |
| **COTA** / CO | Añadir cota |
| **MIRROR** / M | Mirror/Reflejar |
| **ROTAR** / R | Rotar elemento |
| **MÚLTIPLE** / MULT | Copiar múltiiple |
| **BORRAR** / DEL | Borrar selección |
| **SELECCIONAR** / CLK | Seleccionar elemento |
| **ZOOM** / Z | Acercar/alejar |
| **VENTANA** / W | Ventana de zoom |

### Capa Cero (0)

Siempre mantener el contorno general del edificio en la capa 0, que es la capa por defecto y la más importante para operaciones de unión/intersección con otros software CAD.

---

## Recursos Adicionales

### Normativa y Standars

- **UNE-EN ISO 128**: Convenciones para representaciones técnicas
- **CTE (Código Técnico de la Edificación)**: Normativa básica de edificación en España
- **RITE**: Reglamento de instalaciones térmicas en edificios
- **Decreto 84/2013**: Certificado eficiencia energética edificios

### Foros y Comunidades

- **Autodesk Community**: Forum oficial AutoCAD
- **LibreCAD Forum**: Soporte software gratuito
- **Arquitectos Foro**: Comunidad profesional española
- **Energy Certification Spain**: Portal certificadores

### Tutoriales Recomendados

1. **AutoCAD Architecture Essentials**: Curso oficial Autodesk
2. **LibreCAD Tutorials**: youtube.com/librecadtv
3. **Technical Drawing Basic**: youtube.com/technicaldrawing
4. **Energy Building Modeling**: Cursos BIM y certificación

---

## Historial de Versiones

- **v1.0.0**: Versión inicial con guía completa de dibujo técnico, especificaciones de software estrella (AutoCAD Architecture, Microsoft Visio) y guía de integración con Leñador Adrian Bot.
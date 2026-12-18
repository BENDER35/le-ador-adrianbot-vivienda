# Guía Completa en Español - Leñador Adrian Bot

## 1. Resumen de la Categoría Profesional de Arquitectura

La arquitectura es la categoría profesional encargada del diseño, planificación y supervisión de la construcción de edificios. En el contexto de los certificados de eficiencia energética de vivienda en la Comunidad de Madrid, los arquitectos son los profesionales habilitados para:

- **Diseñar y verificar** la envolvente térmica de los edificios
- **Calcular** la demanda energética y las emisiones de CO2
- **Emitir** el certificado de eficiencia energética (con la colaboración de técnicos capacitados)
- **Firmar** proyectos de reforma y rehabilitación energética
- **Asesorar** sobre medidas de mejora de la eficiencia

Para ejercer en España es necesario estar colegiado en un Colegio Oficial de Arquitectos y disponer de habilitación profesional.

## 2. Las Viviendas: Sistema y Metros Cuadrados

### ¿Qué es una vivienda?

Una vivienda es un espacio construido destinado a la residencia de personas. En España se clasifica según:

- **Superficie útil**: Espacio interior medido entre paredes (donde se puede caminar)
- **Superficie construida**: Incluye paredes, tabiques y la mitad de los elementos comunes
- **Superficie construida con elementos comunes**: Suma proporcional de zonas compartidas

### Cálculo de metros cuadrados

**Rectángulo**: 
```
Área = base × altura
Ejemplo: 5 m × 4 m = 20 m²
```

**Círculo**:
```
Área = π × r²
Ejemplo: radio 2 m → 3.1416 × 4 = 12.57 m²
```

**Triángulo**:
```
Área = (base × altura) ÷ 2
Ejemplo: 6 m × 3 m ÷ 2 = 9 m²
```

**Habitación con formas compuestas**: Dividir en figuras simples y sumar:
```
Habitación en L = Rectángulo A + Rectángulo B
```

### Conversión de unidades de medida

| Unidad | Símbolo | Equivalencia |
|--------|---------|--------------|
| 1 metro | m | 100 cm |
| 1 metro cuadrado | m² | 10,000 cm² |
| 1 centímetro | cm | 0.01 m |
| 1 pie | ft | 0.3048 m |
| 1 pulgada | in | 2.54 cm |
| 1 yarda | yd | 0.9144 m |
| 1 kilómetro cuadrado | km² | 1,000,000 m² |
| 1 hectárea | ha | 10,000 m² |

**Ejemplos de conversión**:
- 50 m² = 538.2 pies² (50 × 10.764)
- 100 pies² = 9.29 m² (100 ÷ 10.764)
- 1 hectárea = 10,000 m²

### Sistema constructivo de una vivienda

Una vivienda se compone de:

1. **Cimentación**: Zapatas, losas o pilotes que transmiten cargas al terreno
2. **Estructura**: Pilares, vigas y forjados (hormigón, acero o madera)
3. **Envolvente**: 
   - Fachadas (muros con aislamiento)
   - Cubierta (tejado o azotea)
   - Ventanas y puertas (carpinterías)
   - Suelo en contacto con el terreno
4. **Instalaciones**:
   - Electricidad
   - Fontanería (agua)
   - Calefacción/aire acondicionado (climatización)
   - Ventilación
5. **Acabados**: Pinturas, suelos, revestimientos

La envolvente térmica es clave para el certificado energético: cuanta mejor aislada esté, menor será el consumo y mejor la calificación (letra A).

## 3. Electricidad: Watios y Teoría Básica

### Conceptos fundamentales

| Concepto | Símbolo | Unidad | Descripción |
|----------|---------|--------|-------------|
| Tensión | V | Voltio (V) | Fuerza que empuja la corriente |
| Corriente | I | Amperio (A) | Flujo de electrones |
| Resistencia | R | Ohmio (Ω) | Oposición al paso de corriente |
| Potencia | P | Vatio (W) | Energía consumida por segundo |

### Ley de Ohm
```
V = I × R
```

### Potencia eléctrica
```
P = V × I
```

Ejemplo: Una bombilla conectada a 230 V que consume 0.043 A:
P = 230 × 0.043 = 10 W (bombilla LED de 10 watios)

### ¿Qué son los watios?

El vatio (W) es la unidad de potencia del Sistema Internacional:
- **1 W = 1 Julio por segundo** (energía transferida en un segundo)
- **1 kW = 1,000 W** (kilovatio)
- **1 MW = 1,000,000 W** (megavatio)

Ejemplos reales:
- Bombilla LED: 8-12 W
- Nevera: 150 W (funcionamiento)
- Microondas: 900 W
- Aire acondicionado: 2,500 W
- Horno eléctrico: 2,000 W

### Energía vs. Potencia

- **Potencia (W)**: Rapidez con la que se consume energía
- **Energía (kWh)**: Total consumido en un período

```
Energía (kWh) = Potencia (kW) × Tiempo (horas)
```

Ejemplo: Aire acondicionado de 2 kW funcionando 5 horas:
Energía = 2 kW × 5 h = 10 kWh
Coste (a 0.18 €/kWh) = 1.80 €

### Corriente continua vs. alterna

- **CC (DC)**: Los electrones fluyen en una dirección (pilas, baterías, paneles solares)
- **CA (AC)**: Los electrones cambian de dirección 50 veces por segundo (red eléctrica española)

En España la red doméstica es 230 V CA a 50 Hz.

## 4. Consumo Eléctrico en Viviendas

### Reparto típico del consumo

| Categoría | % del consumo | Watios típicos |
|-----------|---------------|----------------|
| Climatización (calor/frío) | 45-55% | 1,000-3,500 W |
| Agua caliente sanitaria | 15-20% | 1,500-3,000 W |
| Electrodomésticos | 10-15% | 100-2,500 W |
| Iluminación | 5-10% | 8-100 W |
| Electrónica (TV, PC) | 5-10% | 40-600 W |
| Cocina | 5-8% | 800-2,500 W |

### Consumo anual típico en Madrid

| Tipo de vivienda | Consumo anual |
|------------------|---------------|
| Piso 90 m² clase A | 1,500-2,200 kWh |
| Piso 90 m² clase D | 2,500-3,500 kWh |
| Piso 90 m² clase G | 3,800-5,000 kWh |

### Cómo reducir el consumo

1. **Aislamiento**: Mejorar fachadas y ventanas (ahorro 30-50%)
2. **LED**: Cambiar bombillas antiguas (ahorro 80%)
3. **Termostato**: 20-21°C invierno, 24-26°C verano
4. **Standby**: Desconectar aparatos no usados (ahorro 5-10%)
5. **Electrodomésticos A+++**: Renovar equipos viejos

## 5. Dibujo Técnico y Software

### ¿Qué es el dibujo técnico?

Es la representación gráfica normalizada de objetos y espacios. En arquitectura incluye:

- **Plantas**: Vista superior a escala (1:50, 1:100)
- **Alzados/fachadas**: Vista frontal de cada lado del edificio
- **Secciones**: Cortes verticales que muestran el interior
- **Detalles**: Ampliaciones de elementos críticos (1:20, 1:10)

### Escalas más usadas

| Escala | Significado | Uso |
|--------|-------------|-----|
| 1:50 | 1 cm = 50 cm | Plantas de viviendas |
| 1:100 | 1 cm = 1 m | Plantas de edificios |
| 1:20 | 1 cm = 20 cm | Detalles constructivos |
| 1:200 | 1 cm = 2 m | Emplazamientos |

### Software estrella: AutoCAD Architecture

- **Fabricante**: Autodesk
- **Web**: www.autodesk.com/products/autocad-architecture
- **Precio**: Suscripción (~250 €/año) o prueba gratuita 30 días
- **Descarga**: 
  1. Crear cuenta en account.autodesk.com
  2. Ir a products.autodesk.com/autocad-architecture
  3. Pulsar "Download Free Trial"
  4. Ejecutar instalador .exe y seguir asistente

### Microsoft Visio (software estrella complementario)

- **Fabricante**: Microsoft
- **Web**: www.microsoft.com/microsoft-365/visio/flowchart-software
- **Precio**: 
  - Visio Plan 1: ~6 €/mes
  - Visio Plan 2: ~13 €/mes
  - Visio Standard 2021: ~279 € (pago único)
- **Descarga**:
  1. Entrar con cuenta Microsoft
  2. Elegir plan y descargar
  3. Instalar desde Office 365 o instalador

Visio es ideal para diagramas de distribución, esquemas de instalaciones y documentación de trámites, aunque no sustituye a un CAD técnico para certificación oficial.

### Alternativas gratuitas

| Software | Web | Licencia |
|----------|-----|----------|
| LibreCAD | www.librecad.org | Gratuita (GPL) |
| QCAD | www.qcad.org | Gratuita (Community) |
| Sweet Home 3D | www.sweethome3d.com | Gratuita |
| SketchUp Free | www.sketchup.com/plans-and-pricing/sketchup-free | Gratuita (web) |

### Formatos de archivo para certificación

- **DXF**: Intercambio universal CAD
- **DWG**: Nativo AutoCAD
- **PDF**: Documentación final
- **JSON/CSV**: Datos para el Leñador Adrian Bot

---

*Guía completa del Leñador Adrian Bot v1.0.0 - Comunidad de Madrid*
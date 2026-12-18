# Guía de Electricidad: Watios y Teoría Básica

## Introducción a la Electricidad

La electricidad es una forma de energía que se manifesta mediante el movimiento de cargas eléctricas. Esta guía explica los conceptos fundamentales que todo profesional y usuario necesita conocer para trabajar con certificados de vivienda energética y comprender el consumo eléctrico de los edificios.

## Conceptos Fundamentales

### 1. Carga Eléctrica

La carga eléctrica es una propiedad fundamental de la materia. Existen dos tipos de cargas:

- **Carga positiva**: Protones del núcleo atómico
- **Carga negativa**: Electrones que orbitan el núcleo

En los conductores (como los metales), los electrones son libres de moverse, creando la corriente eléctrica cuando hay un movimiento ordenado de estos electrones.

### 2. Corriente Eléctrica (I)

La corriente eléctrica es el flujo de cargas eléctricas a través de un punto del conductor por unidad de tiempo.

- **Símbolo**: I (intensidad)
- **Unidad**: Amperio (A)
- **Definición**: 1 Amperio = 1 Culombio por segundo

**Tipos de corriente**:
- **CC (Corriente Continua)**: Flujo unidireccional (baterías, fuentes DC)
- **CA (Corriente Alterna)**: Oscila direccionalmente (red eléctrica doméstica)

### 3. Tensión o Voltaje (V)

La tensión es la diferencia de potencial eléctrico entre dos puntos. Es la "fuerza" que impulsa la corriente a través del circuito.

- **Símbolo**: V
- **Unidad**: Voltio (V)
- **Definición**: 1 Voltio = 1 Julio por Culombio (1 V = 1 J/C)

**Fuentes de tensión comunes**:
- Batterías: 1.5 V, 9 V, 12 V
- Red doméstica: 230 V (CA) en Europa
- Red industrial: 400 V (CA) trifásica

### 4. Resistencia Eléctrica (R)

La resistencia oponerse al paso de la corriente a través de un conductor.

- **Símbolo**: R
- **Unidad**: Ohmio (Ω)
- **Ley de Ohm**: La relación fundamental

### 5. Ley de Ohm

La relación entre tensión, corriente y resistencia:

```
V = I × R
```

O reorganizada:

```
I = V ÷ R
R = V ÷ I
```

**Aplicaciones prácticas**:
- Calcular el valor de resistencia necesario
- Determinar la corriente que fluirá en un circuito
- Seleccionar la tensión adecuada para un dispositivo

## El Wattio (W): Unidad de Potencia

### Definición

El **vatio** (símbolo: W) es la unidad de potencia en el Sistema Internacional (SI). Un wattio representa una tasa de energía de un julio por segundo.

### Fórmula de Potencia Eléctrica

```
P = V × I
```

Donde:
- P = Potencia en vatios (W)
- V = Tensión en voltios (V)
- I = Corriente en amperios (A)

### Potencia en Circuitos

#### Potencia en Resistores

Cuando la corriente pasa a través de una resistencia, se disipa energía en forma de calor:

```
P = I² × R   (Corriente al cuadrado por resistencia)
O
P = V² ÷ R   (Tensión al cuadrado entre resistencia)
```

#### Potencia en la Red Doméstica

Para la red de 230 V:

```
P (W) = 230 (V) × I (A)
```

**Ejemplos prácticos**:
- Una bombilla LED de 10 W con tensión de 230 V consume: I = P ÷ V = 10 ÷ 230 ≈ 0.043 A (43 mA)
- Un aspirador de 2,000 A con tensión de 230 V: P = 230 × 2 = 460 W... espera, sería 2,000 W
- Un calentador de 2,500 W a 230 V: I = P ÷ V = 2,500 ÷ 230 ≈ 10.9 A

### Potencia Contratada

En la factura eléctrica, la potencia contratada es el máximo que puede consumir simultáneamente:

- **Potencias residenciales comunes**: 3.45 kW, 4.6 kW, 5.75 kW, 6.9 kW
- **Cálculo del costo**: La potencia contratizada tiene un costo fijo mensual
- **Potencia excedida**: Si se supera, el interruptor general salta (ICP - Interruptor de Contraloría de Potencia)

### Kilovatio-hora (kWh): Energía Consumida

El kWh es la unidad de energía que facturan las compañías eléctricas:

```
Energía (kWh) = Potencia (kW) × Tiempo (horas)
```

**Ejemplo**:
- Una bombilla de 60 W (0.06 kW) encendida 10 horas: 0.06 × 10 = 0.6 kWh
- Un horno de 2,000 W (2 kW) usado 1 hora: 2 × 1 = 2 kWh
- Una lavadora de 500 W usada 2 horas: 0.5 × 2 = 1 kWh

**Costo estimado** (precio medio ~0.18€/kWh):
- 0.6 kWh × 0.18€ = 0.11€ (bombilla 10 horas)
- 2 kWh × 0.18€ = 0.36€ (horno 1 hora)
- 1 kWh × 0.18€ = 0.18€ (lavadora 2 horas)

## Teoría Básica Adicional

### Potencia Instantánea vs. Energía Total

- **Potencia instantánea**: Cuánta potencia está consumiendo un dispositivo en este momento (watios)
- **Energía total**: Cuánta energía se ha consumido en el tiempo (vatios-hora o kilovatios-hora)

### Factor de Potencia (φ)

En circuitos de corriente alterna (CA), el factor de potencia indica qué tan eficientemente se usa la electricidad:

- **φ = 1**: Todo el poder útil (circuitos resistivos)
- **φ < 1**: Hay potencia reactiva (motores, transformadores, luminarias con balastro)
- **Corrección**: Se pueden usar condensadores para mejorar el factor de potencia

### Seguridad Eléctrica

#### Potencias Peligrosas

- **1 mA**: Sensación de cosquilleo leve
- **5-10 mA**: Contracción muscular, no puede soltar el conductor
- **10-50 mA**: Fibrilaría ventricular (riesgo de muerte cardíaca)
- **>50 mA**: Quemaduras graves, muerte segura

#### Medidas de Seguridad

- **Tierra (PE)**: Protección contra fugas de corriente
- **Diferenciales**: Detectan corrientes de fuga y cortan la alimentación
- **Tensión máxima segura**: < 24 V en entornos húmedos o peligrosos
- **Instrucciones**: Nunca trabajar con electricidad mojada, usar herramientas aisladas

### Potencias Comunes en Viviendas

| Dispositivo | Potencia (W) | Corriente a 230V (A) |
|-------------|--------------|---------------------|
| Bombilla LED | 8-12 W | 0.035-0.05 A |
| Bombilla incandescente | 60-100 W | 0.26-0.43 A |
| Bombilla ahorro energético | 11-20 W | 0.05-0.09 A |
| Televisión LED 42" | 40-80 W | 0.17-0.35 A |
| Ordenador desktop | 300-600 W | 1.3-2.6 A |
| Portátil | 65-120 W | 0.28-0.52 A |
| Nevera pequeña | 100-200 W | 0.43-0.87 A |
| Microondas | 800-1,200 W | 3.5-5.2 A |
| Lavadora | 500-2,200 W | 2.2-9.6 A |
| Aire acondicionado (split 12,000 BTU) | 3,500 W | 15.2 A |
| Caldera eléctrica | 2,000-4,500 W | 8.7-19.6 A |
| Horno eléctrico | 1,000-2,500 W | 4.3-10.9 A |
| Dishwasher | 1,200-2,400 W | 5.2-10.4 A |

### Eficiencia Energética y Potencia

La calificación de eficiencia energética (etiqueta A a G) está directamente relacionada con el consumo de potencia:

- **Clase A**: Diseñada para minimizar el consumo de vatios
- **Clase G**: Mayor consumo de potencia para misma función
- **Diferencia**: Una clase A puede consumir hasta un 50-70% menos que una clase G

### Potencias Renovables

- **Paneles fotovoltaicos**: Potencia en Wp (vatios pico), típicamente 300-500 W por panel
- **Inversores**: Convierten CC a CA, dimensiónados por la potencia total de los paneles
- **Baterías**: Capacidad en kWh, potencia de carga/descarga en kW

---

## Resumen Rápido

| Magnitud | Símbolo | Unidad | Fórmula |
|----------|---------|--------|---------|
| Tensión | V | Voltio (V) | - |
| Corriente | I | Amperio (A) | - |
| Resistencia | R | Ohmio (Ω) | V = I × R |
| Potencia | P | Vatio (W) | P = V × I |
| Energía | E | Kilovatio-hora (kWh) | E = P × t |

---

## Aplicación Práctica en el Leñador Adrian Bot

La aplicación considera estos conceptos al:

1. **Calcular la demanda energética** de la vivienda en kWh/año
2. **Evaluar la eficiencia** basándose en la clasificación A-G
3. **Estimar consumos** futuros post-certificación
4. **Recomendar mejoras** para optimizar la potencia contratada
5. **Generar reportes** compatibles con normativa eléctrica
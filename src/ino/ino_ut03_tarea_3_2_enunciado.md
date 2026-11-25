# UT03 · Tarea 3.2 — Programación de microcontroladores

La tarea consiste en implementar el control de la luz trasera de una bicicleta, la cual tiene varios modos de funcionamiento, pudiendo encender/apagar uno o dos leds, según se describe más adelante.

### a) Crear una copia del proyecto

1. Accede al [proyecto de Wokwi compartido por el profesor](https://wokwi.com/projects/481011202250773505).
2. Inicia sesión en Wokwi con tu **cuenta de GitHub**.
3. Utiliza la opción **«Save a copy»** para guardar una copia del proyecto en tu propia cuenta de Wokwi.

A partir de ese momento, trabajarás sobre tu copia, sin modificar el proyecto original del profesor.

### b) Identificar al autor del programa

Añade en la **primera línea del código** un comentario con tu nombre y apellidos completos.

Por ejemplo:

```cpp
// Nombre Apellido1 Apellido2
```

### c) Crear el método `CheckBOTON()`

Al final del código, crea un método `CheckBOTON()`, sin parámetros ni valor de retorno, que compruebe si `BOTON` está pulsado y, en ese caso, invoque al método `EsperarBOTON()` proporcionado para esperar a que se libere.

**Ayuda:** En los siguientes apartados tendrás que incorporar instrucciones justo antes de la invocación a `EsperarBOTON()`.

### d) Declarar e inicializar estado

Declara una variable global `estado`, de tipo `byte`, e inicialízala en `setup()` con el valor `EST_APAGA`.

### e) Comprobar botón con CheckBOTON()

Modifica el bucle principal para que invoque al método `CheckBOTON()` justo después de la espera de 10 ms que se realiza para no saturar el emulador.

Deja comentado el resto del código para que no se ejecute de momento, aunque te vendrá bien tenerlo después.

### f) Cambiar el estado con el botón

Modifica el método `CheckBOTON()` para que, con cada pulsación del botón, incremente en 1 el valor de `estado`. Si el valor supera 4, deberá volver a 0.

De esta forma, las pulsaciones sucesivas harán que `estado` recorra los valores **0, 1, 2, 3, 4, 0, 1...**

### g) Controlar las luces según el estado

**Ayuda importante:** Aprovecha el código que has dejado comentado antes y ten en cuenta que no pasa nada si en cada iteración del bucle principal se ejecutan comandos de encendido/apagado o esperas innecesarias, si eso hace que te resulte más fácil implementar lo que se pide.

Escribe las sentencias necesarias en el bucle principal para encender y apagar los LED según el valor actual de `estado`:

- **0 (`EST_APAGA`):** Ambos LED permanecen apagados.
- **1 (`EST_BLINK_1`):** Ambos LED parpadean simultáneamente de forma continua.
- **2 (`EST_BLINK_2`):** Ambos LED parpadean de forma alterna: cuando uno está encendido, el otro está apagado, y viceversa.
- **3 (`EST_FIJO_1`):** Solo el LED `LUZ_1` permanece encendido.
- **4 (`EST_FIJO_2`):** Ambos LED permanecen encendidos.

Para los parpadeos, utiliza la constante `BLINK_MS` ya definida (150 ms).

## Criterios de calificación (10 puntos)

- **b) Identificar al autor — 0,5 puntos**
  - **b.1** Poner el nombre completo como comentario: **0,5**
- **c) Crear el método `CheckBOTON()` — 1,5 puntos**
  - **c.1** Crear el esqueleto del método: **0,3**
  - **c.2** Ubicarlo correctamente: **0,2**
  - **c.3** Implementar la detección del botón pulsado: **0,5**
  - **c.4** Invocar a la espera cuando se pulsa: **0,5**
- **d) Declarar e inicializar estado — 1 punto**
  - **d.1** Declarar la variable en el lugar adecuado y con el tipo correcto: **0,5**
  - **d.2** Inicializar su valor: **0,5**
- **e) Comprobar botón con `CheckBOTON()` — 1 punto**
  - **e.1** Invocar al método: **0,5**
  - **e.2** Ubicar correctamente la invocación: **0,5**
- **f) Cambiar el estado con el botón — 1,5 puntos**
  - **f.1** Incrementar correctamente el estado: **0,5**
  - **f.2** Volver a cero cuando se supera el valor 4: **0,5**
  - **f.3** Realizar el cambio con el botón pulsado y antes de esperar su liberación: **0,5**
- **g) Controlar las luces según el estado — 4,5 puntos**
  - **g.1** Gestionar correctamente el estado 0 (ambos LED apagados): **0,5**
  - **g.2** Gestionar correctamente el estado 1 (parpadeo simultáneo): **1,25**
  - **g.3** Gestionar correctamente el estado 2 (parpadeo alterno): **1,25**
  - **g.4** Gestionar correctamente el estado 3 (solo `LUZ_1` encendido): **0,75**
  - **g.5** Gestionar correctamente el estado 4 (ambos LED encendidos): **0,75**

**TOTAL: 10 puntos**

## Entrega

Guarda el código fuente de tu solución en un archivo llamado `tarea_3_2.ino`, dentro de la siguiente ruta de tu repositorio:

```text
ino/ut03/tarea_3_2/tarea_3_2.ino
```

Registra los cambios mediante un *commit* con el mensaje:

```text
UT03 INO Entrega tarea_3_2
```

Finalmente, sube el commit a tu repositorio remoto.

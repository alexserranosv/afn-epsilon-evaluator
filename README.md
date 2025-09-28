# AFN-ε Evaluator

## Evaluador de Expresiones Regulares mediante Autómatas Finitos No Deterministas con Transiciones Épsilon

### Autómatas y Compiladores

---

## Descripción

Este proyecto implementa un **evaluador de expresiones regulares** utilizando **Autómatas Finitos No Deterministas con transiciones εpsilon (AFN-ε)**. La aplicación está desarrollada en **C# .NET 9.0** siguiendo principios de **Programación Orientada a Objetos (POO)**.

El sistema permite:
- ✅ Definir AFN-ε mediante su quíntuplo (K, Σ, Δ, s, F) **de forma interactiva**
- ✅ Evaluar palabras de entrada contra expresiones regulares **con entrada del usuario**
- ✅ Implementar algoritmos de cerradura εpsilon
- ✅ Mostrar tablas de transiciones de estados
- ✅ Validar elementos del quíntuplo paso a paso
- ✅ **Interfaz de usuario interactiva por consola**

## Arquitectura del Sistema

### Diseño de Clases (POO)

```
AFNEpsilon (Clase Principal)
├── Estado (Clase Complementaria)
├── Transicion (Clase Complementaria)
├── Alfabeto (Clase Complementaria)
└── EvaluadorAFN (Clase Complementaria)
```

### Restricciones de Diseño Cumplidas

✅ **A. Esquema múltiple de Clases**: Implementación con clase principal y clases complementarias  
✅ **B. Clases complementarias**: Usadas como miembros de la clase principal  
✅ **C. Funcionamiento esperado**: Métodos para recibir quíntuplo y evaluar palabras  
✅ **D. Fundamentado en AFN-ε**: Implementación real del algoritmo de cerradura épsilon  
✅ **E. Sin uso de namespaces de expresiones regulares**: Implementación desde cero  

## Características Principales

### Clase Principal: `AFNEpsilon`

#### Métodos Públicos Obligatorios:
- **`AgregarEstados(string[])`**: Agrega estados al conjunto K
- **`DefinirAlfabeto(char[])`**: Define el alfabeto Σ  
- **`AgregarTransicion(string, char, string)`**: Agrega transiciones al conjunto Δ
- **`DefinirEstadoInicial(string)`**: Establece el estado inicial s
- **`DefinirEstadosFinales(string[])`**: Define los estados finales F
- **`EvaluarPalabra(string)`**: Evalúa una palabra de entrada
- **`LimpiarAutomata()`**: Limpia el quíntuplo para reutilizar el objeto

#### Propiedad Pública:
- **`QuintuploCompleto`**: Indica si el quíntuplo está completo y válido

#### Métodos de Utilidad:
- **`ImprimirTablaTransiciones()`**: Muestra la tabla de transiciones
- **`ObtenerInformacionQuintuplo()`**: Obtiene información del quíntuplo

### Clases Complementarias

#### `Estado`
- Representa un estado individual del AFN-ε
- Maneja transiciones desde el estado
- Identifica estados iniciales y finales

#### `Transicion`  
- Representa una transición entre dos estados
- Almacena estado origen, símbolo y estado destino
- Soporte para transiciones épsilon

#### `Alfabeto`
- Gestiona los símbolos válidos (letras y dígitos)
- Valida palabras de entrada
- Configura símbolo épsilon personalizable

#### `EvaluadorAFN`
- Implementa el algoritmo de evaluación AFN-ε
- Calcula cerradura épsilon
- Procesa transiciones no deterministas

## Algoritmo AFN-ε Implementado

### Cerradura Épsilon
```
CERR-ε(q) = {estados alcanzables desde q usando solo transiciones ε}
```

### Evaluación de Palabras
1. **Inicio**: Calcular `CERR-ε(estado_inicial)`
2. **Para cada símbolo**: 
   - Obtener transiciones normales
   - Calcular cerradura épsilon del resultado
3. **Final**: Verificar si algún estado final está en el conjunto

### Códigos de Resultado
- **`'e'`**: Error - Quíntuplo incompleto
- **`'p'`**: Palabra inválida - Símbolos no del alfabeto
- **`'s'`**: Satisface - Palabra aceptada por la expresión regular
- **`'n'`**: No satisface - Palabra rechazada

## Uso Interactivo

### Ejecución del Programa

Al ejecutar el programa, se presenta un menú interactivo:

```
============================================================
OPCIONES:
1. Definir nuevo AFN-ε
2. Evaluar palabras
3. Mostrar tabla de transiciones
4. Mostrar información del quíntuplo
5. Limpiar autómata
6. Salir
============================================================
```

### Opción 1: Definir AFN-ε Interactivamente

El programa guiará al usuario paso a paso para definir el quíntuplo:

#### 1. Estados (K)
```
1. Ingrese los estados separados por comas (ej: q0,q1,q2,q3): q0,q1,q2
   Estados agregados: ✓
```

#### 2. Alfabeto (Σ)
```
2. Ingrese los símbolos del alfabeto separados por comas (ej: a,b,c): a,b
   Alfabeto definido: ✓
```

#### 3. Transiciones (δ)
```
3. Ingrese las transiciones (formato: origen,simbolo,destino)
   Para transiciones εpsilon use '#' como símbolo
   Ejemplo: q0,a,q1 o q0,#,q2 (para εpsilon)
   Escriba 'fin' cuando termine:
q0,a,q1
   Transición q0 --a--> q1: ✓
q1,b,q2
   Transición q1 --b--> q2: ✓
fin
```

#### 4. Estado Inicial (s)
```
4. Ingrese el estado inicial (ej: q0): q0
   Estado inicial definido: ✓
```

#### 5. Estados Finales (F)
```
5. Ingrese los estados finales separados por comas (ej: q3,q4): q2
   Estados finales definidos: ✓
```

### Opción 2: Evaluar Palabras

```
=== EVALUAR PALABRAS ===
Ingrese palabras para evaluar (una por línea)
Para palabra vacía, presione Enter sin escribir nada
Escriba 'fin' para terminar

ab
Palabra "ab" -> s (SATISFACE - Palabra aceptada)

a
Palabra "a" -> n (NO SATISFACE - Palabra rechazada)

fin
```

### Ejemplo Completo: Expresión Regular `a*b+`

**Entrada del usuario:**
- Estados: `q0,q1,q2`
- Alfabeto: `a,b`
- Transiciones: `q0,a,q0`, `q0,b,q1`, `q1,b,q2`, `q2,b,q2`
- Estado inicial: `q0`
- Estados finales: `q2`

**Palabras de prueba:**
- ✅ `"bb"`, `"abb"`, `"aaabb"` (aceptadas)
- ❌ `"b"`, `"ab"`, `"a"` (rechazadas)

## Compilación y Ejecución

### Requisitos
- .NET 9.0 o superior
- Windows/Linux/macOS

### Comandos
```bash
# Compilar
dotnet build

# Ejecutar
dotnet run

# Limpiar
dotnet clean
```

## Estructura del Proyecto

```
AFNEpsilonEvaluator/
├── AFNEpsilon.cs           # Clase principal
├── Estado.cs               # Clase Estado
├── Transicion.cs           # Clase Transición  
├── Alfabeto.cs             # Clase Alfabeto
├── EvaluadorAFN.cs         # Clase Evaluador
├── Program.cs              # Programa principal con ejemplos
├── AFNEpsilonEvaluator.csproj
└── README.md
```

## Características del Modo Interactivo

1. **Definición guiada paso a paso**: El programa guía al usuario para definir cada componente del quíntuplo
2. **Validación en tiempo real**: Confirmación inmediata de cada elemento agregado
3. **Ejemplos en los prompts**: Cada entrada incluye un ejemplo del formato esperado
4. **Evaluación de múltiples palabras**: Permite probar tantas palabras como sea necesario
5. **Reutilización del autómata**: Opción de limpiar y definir nuevos autómatas sin reiniciar

## Validaciones Implementadas

- ✅ Validación de símbolos del alfabeto (solo letras y dígitos)
- ✅ Verificación de completitud del quíntuplo
- ✅ Validación de existencia de estados en transiciones
- ✅ Prevención de transiciones con símbolos inválidos
- ✅ Gestión de estados iniciales y finales únicos/múltiples

## Características Avanzadas

- 🔄 **Reutilización**: Método `LimpiarAutomata()` para múltiples evaluaciones
- 📊 **Visualización**: Tabla de transiciones con marcadores de estados especiales
- 🐛 **Depuración**: Información detallada del quíntuplo
- ⚡ **Eficiencia**: Uso de HashSet para operaciones de conjuntos
- 🔧 **Flexibilidad**: Símbolo épsilon configurable

## Fundamentación Teórica

Este proyecto se basa en los conceptos fundamentales de:
- **Teoría de Autómatas**: AFN-ε y su equivalencia con expresiones regulares
- **Algoritmo de Conversión**: Método de conjuntos de estados
- **Cerradura Épsilon**: Cálculo de estados alcanzables sin consumir entrada
- **Lenguajes Regulares**: Reconocimiento mediante autómatas finitos

---

**Desarrollado para el curso de Autómatas y Compiladores**  
**2024**

# AFN-ε Evaluator

## Evaluador de Expresiones Regulares mediante Autómatas Finitos No Deterministas con Transiciones Épsilon

### Autómatas y Compiladores

---

## Descripción

Este proyecto implementa un **evaluador de expresiones regulares** utilizando **Autómatas Finitos No Deterministas con transiciones épsilon (AFN-ε)**. La aplicación está desarrollada en **C# .NET 6** siguiendo principios de **Programación Orientada a Objetos (POO)**.

El sistema permite:
- ✅ Definir AFN-ε mediante su quíntuplo (K, Σ, Δ, s, F)
- ✅ Evaluar palabras de entrada contra expresiones regulares
- ✅ Implementar algoritmos de cerradura épsilon
- ✅ Mostrar tablas de transiciones de estados
- ✅ Validar elementos del quíntuplo paso a paso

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

## Ejemplos de Uso

### Ejemplo 1: Expresión Regular `(aa*|bb*)c`

```csharp
AFNEpsilon afn = new AFNEpsilon('#'); // '#' como símbolo épsilon

// Definir quíntuplo
afn.AgregarEstados(new string[] { "q0", "q1", "q2", "q3", "q4", "q5", "q6" });
afn.DefinirAlfabeto(new char[] { 'a', 'b', 'c' });

// Transiciones épsilon para unión
afn.AgregarTransicion("q0", '#', "q1"); // rama aa*
afn.AgregarTransicion("q0", '#', "q3"); // rama bb*

// Rama aa*
afn.AgregarTransicion("q1", 'a', "q2");
afn.AgregarTransicion("q2", 'a', "q2"); // bucle a*
afn.AgregarTransicion("q2", '#', "q5");

// Rama bb*
afn.AgregarTransicion("q3", 'b', "q4");
afn.AgregarTransicion("q4", 'b', "q4"); // bucle b*
afn.AgregarTransicion("q4", '#', "q5");

// Concatenación con c
afn.AgregarTransicion("q5", 'c', "q6");

afn.DefinirEstadoInicial("q0");
afn.DefinirEstadosFinales(new string[] { "q6" });

// Evaluar palabras
Console.WriteLine(afn.EvaluarPalabra("ac"));    // 's' - acepta
Console.WriteLine(afn.EvaluarPalabra("bbc"));   // 's' - acepta  
Console.WriteLine(afn.EvaluarPalabra("abc"));   // 'n' - rechaza
```

### Palabras Aceptadas:
- ✅ `"ac"`, `"aac"`, `"aaac"` (rama aa*)
- ✅ `"bc"`, `"bbc"`, `"bbbc"` (rama bb*)
- ❌ `"abc"`, `"c"`, `""` (no cumplen la expresión)

## Compilación y Ejecución

### Requisitos
- .NET 6.0 o superior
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

## Ejemplos Incluidos

1. **Expresión `(aa*|bb*)c`**: Unión de lenguajes con concatenación
2. **Expresión `a*b+`**: Cerradura de Kleene y cerradura positiva
3. **AFN-ε complejo**: Múltiples transiciones épsilon y estados finales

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

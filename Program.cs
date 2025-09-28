using System;

namespace AFNEpsilonEvaluator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== EVALUADOR DE EXPRESIONES REGULARES MEDIANTE AFN-ε ===");
            Console.WriteLine("Autómatas y Compiladores\n");

            // Ejemplo 1: AFN-ε que acepta (aa*|bb*)c - basado en los PDFs
            EjemploAFNExpresionRegular1();

            Console.WriteLine("\n" + new string('=', 80) + "\n");

            // Ejemplo 2: AFN-ε que acepta a*b+ (una o más b's precedidas por cero o más a's)
            EjemploAFNExpresionRegular2();

            Console.WriteLine("\n" + new string('=', 80) + "\n");

            // Ejemplo 3: AFN-ε más complejo con múltiples transiciones épsilon
            EjemploAFNComplejoConEpsilon();

            Console.WriteLine("\nPresiona cualquier tecla para continuar...");
            Console.ReadKey();
        }

        /// <summary>
        /// Ejemplo 1: AFN-ε que acepta (aa*|bb*)c
        /// Basado en el ejemplo de la Sesión 5 de los PDFs
        /// </summary>
        static void EjemploAFNExpresionRegular1()
        {
            Console.WriteLine("EJEMPLO 1: AFN-ε que acepta la expresión regular (aa*|bb*)c");
            Console.WriteLine("Esta expresión acepta palabras que:");
            Console.WriteLine("- Empiecen con 'a' seguida de cero o más 'a', terminando en 'c'");
            Console.WriteLine("- O empiecen con 'b' seguida de cero o más 'b', terminando en 'c'");
            Console.WriteLine();

            // Crear instancia del AFN-ε usando '#' como símbolo épsilon
            AFNEpsilon afn = new AFNEpsilon('#');

            // Definir el quíntuplo paso a paso
            Console.WriteLine("Definiendo el AFN-ε...");

            // K: Conjunto de estados
            bool estadosOK = afn.AgregarEstados(new string[] { "q0", "q1", "q2", "q3", "q4", "q5", "q6" });
            Console.WriteLine($"Estados agregados: {(estadosOK ? "✓" : "✗")}");

            // Σ: Alfabeto
            bool alfabetoOK = afn.DefinirAlfabeto(new char[] { 'a', 'b', 'c' });
            Console.WriteLine($"Alfabeto definido: {(alfabetoOK ? "✓" : "✗")}");

            // δ: Función de transición
            Console.WriteLine("Agregando transiciones...");
            afn.AgregarTransicion("q0", '#', "q1"); // épsilon a rama aa*
            afn.AgregarTransicion("q0", '#', "q3"); // épsilon a rama bb*
            
            // Rama aa*
            afn.AgregarTransicion("q1", 'a', "q2");
            afn.AgregarTransicion("q2", 'a', "q2"); // bucle para a*
            afn.AgregarTransicion("q2", '#', "q5"); // épsilon a estado común
            
            // Rama bb*
            afn.AgregarTransicion("q3", 'b', "q4");
            afn.AgregarTransicion("q4", 'b', "q4"); // bucle para b*
            afn.AgregarTransicion("q4", '#', "q5"); // épsilon a estado común
            
            // Transición final
            afn.AgregarTransicion("q5", 'c', "q6");

            // s: Estado inicial
            bool inicialOK = afn.DefinirEstadoInicial("q0");
            Console.WriteLine($"Estado inicial definido: {(inicialOK ? "✓" : "✗")}");

            // F: Estados finales
            bool finalesOK = afn.DefinirEstadosFinales(new string[] { "q6" });
            Console.WriteLine($"Estados finales definidos: {(finalesOK ? "✓" : "✗")}");

            Console.WriteLine($"\nQuíntuplo completo: {(afn.QuintuploCompleto ? "✓ SÍ" : "✗ NO")}");
            Console.WriteLine(afn.ObtenerInformacionQuintuplo());

            // Mostrar tabla de transiciones
            afn.ImprimirTablaTransiciones();

            // Probar palabras
            Console.WriteLine("\n=== PRUEBAS DE PALABRAS ===");
            string[] palabrasPrueba = { "ac", "aac", "aaac", "bc", "bbc", "bbbc", "abc", "abbc", "c", "" };
            
            foreach (string palabra in palabrasPrueba)
            {
                char resultado = afn.EvaluarPalabra(palabra);
                string palabraStr = string.IsNullOrEmpty(palabra) ? "ε (vacía)" : $"\"{palabra}\"";
                string estadoStr = InterpretarResultado(resultado);
                Console.WriteLine($"Palabra {palabraStr,-12} -> {resultado} ({estadoStr})");
            }
        }

        /// <summary>
        /// Ejemplo 2: AFN-ε que acepta a*b+
        /// </summary>
        static void EjemploAFNExpresionRegular2()
        {
            Console.WriteLine("EJEMPLO 2: AFN-ε que acepta la expresión regular a*b+");
            Console.WriteLine("Esta expresión acepta palabras que:");
            Console.WriteLine("- Tienen cero o más 'a' seguidas de una o más 'b'");
            Console.WriteLine();

            AFNEpsilon afn = new AFNEpsilon('#');

            // Definir el AFN-ε
            afn.AgregarEstados(new string[] { "q0", "q1", "q2" });
            afn.DefinirAlfabeto(new char[] { 'a', 'b' });
            
            // Transiciones
            afn.AgregarTransicion("q0", 'a', "q0"); // bucle para a*
            afn.AgregarTransicion("q0", 'b', "q1"); // primera b obligatoria
            afn.AgregarTransicion("q1", 'b', "q2"); // transición a estado final
            afn.AgregarTransicion("q2", 'b', "q2"); // bucle para b+ (más b's)
            
            afn.DefinirEstadoInicial("q0");
            afn.DefinirEstadosFinales(new string[] { "q2" });

            Console.WriteLine(afn.ObtenerInformacionQuintuplo());
            afn.ImprimirTablaTransiciones();

            Console.WriteLine("\n=== PRUEBAS DE PALABRAS ===");
            string[] palabras = { "b", "bb", "ab", "abb", "aab", "aaabb", "a", "ba", "" };
            
            foreach (string palabra in palabras)
            {
                char resultado = afn.EvaluarPalabra(palabra);
                string palabraStr = string.IsNullOrEmpty(palabra) ? "ε (vacía)" : $"\"{palabra}\"";
                string estadoStr = InterpretarResultado(resultado);
                Console.WriteLine($"Palabra {palabraStr,-12} -> {resultado} ({estadoStr})");
            }
        }

        /// <summary>
        /// Ejemplo 3: AFN-ε más complejo con múltiples transiciones épsilon
        /// </summary>
        static void EjemploAFNComplejoConEpsilon()
        {
            Console.WriteLine("EJEMPLO 3: AFN-ε complejo con múltiples transiciones épsilon");
            Console.WriteLine("AFN-ε que demuestra el uso avanzado de transiciones vacías");
            Console.WriteLine();

            AFNEpsilon afn = new AFNEpsilon('#');

            // Estados más complejos
            afn.AgregarEstados(new string[] { "s", "p1", "p2", "p3", "f1", "f2" });
            afn.DefinirAlfabeto(new char[] { 'x', 'y', 'z' });
            
            // Red de transiciones con múltiples épsilons
            afn.AgregarTransicion("s", '#', "p1");   // épsilon inicial
            afn.AgregarTransicion("s", '#', "p2");   // otra opción épsilon
            afn.AgregarTransicion("p1", 'x', "p3");
            afn.AgregarTransicion("p2", 'y', "p3");
            afn.AgregarTransicion("p3", '#', "f1");  // épsilon a final
            afn.AgregarTransicion("p3", 'z', "f2");  // o transición normal
            afn.AgregarTransicion("f1", '#', "f2");  // épsilon entre finales
            
            afn.DefinirEstadoInicial("s");
            afn.DefinirEstadosFinales(new string[] { "f1", "f2" });

            Console.WriteLine(afn.ObtenerInformacionQuintuplo());
            afn.ImprimirTablaTransiciones();

            Console.WriteLine("\n=== PRUEBAS DE PALABRAS ===");
            string[] palabras = { "x", "y", "xz", "yz", "z", "xy", "" };
            
            foreach (string palabra in palabras)
            {
                char resultado = afn.EvaluarPalabra(palabra);
                string palabraStr = string.IsNullOrEmpty(palabra) ? "ε (vacía)" : $"\"{palabra}\"";
                string estadoStr = InterpretarResultado(resultado);
                Console.WriteLine($"Palabra {palabraStr,-12} -> {resultado} ({estadoStr})");
            }

            // Demostrar limpieza de autómata
            Console.WriteLine("\n=== LIMPIANDO AUTÓMATA ===");
            afn.LimpiarAutomata();
            Console.WriteLine($"Quíntuplo después de limpiar: {(afn.QuintuploCompleto ? "Completo" : "Incompleto")}");
        }

        /// <summary>
        /// Interpreta el resultado de la evaluación
        /// </summary>
        static string InterpretarResultado(char resultado)
        {
            return resultado switch
            {
                'e' => "ERROR - Quíntuplo incompleto",
                'p' => "PALABRA INVÁLIDA - Símbolos no del alfabeto",
                's' => "SATISFACE - Palabra aceptada",
                'n' => "NO SATISFACE - Palabra rechazada",
                _ => "RESULTADO DESCONOCIDO"
            };
        }
    }
}

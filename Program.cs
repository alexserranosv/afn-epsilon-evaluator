using System;
using System.Linq;

namespace AFNEpsilonEvaluator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== EVALUADOR DE EXPRESIONES REGULARES MEDIANTE AFN-ε ===");
            Console.WriteLine("Autómatas y Compiladores\n");

            AFNEpsilon afn = new AFNEpsilon('#');
            bool continuar = true;

            while (continuar)
            {
                Console.WriteLine("\n" + new string('=', 60));
                Console.WriteLine("OPCIONES:");
                Console.WriteLine("1. Definir nuevo AFN-ε");
                Console.WriteLine("2. Evaluar palabras");
                Console.WriteLine("3. Mostrar tabla de transiciones");
                Console.WriteLine("4. Mostrar información del quíntuplo");
                Console.WriteLine("5. Limpiar autómata");
                Console.WriteLine("6. Salir");
                Console.WriteLine(new string('=', 60));
                Console.Write("Seleccione una opción (1-6): ");

                string opcion = Console.ReadLine();
                Console.WriteLine();

                switch (opcion)
                {
                    case "1":
                        DefinirAFNInteractivo(afn);
                        break;
                    case "2":
                        EvaluarPalabras(afn);
                        break;
                    case "3":
                        afn.ImprimirTablaTransiciones();
                        break;
                    case "4":
                        Console.WriteLine(afn.ObtenerInformacionQuintuplo());
                        break;
                    case "5":
                        afn.LimpiarAutomata();
                        Console.WriteLine("Autómata limpiado correctamente.");
                        break;
                    case "6":
                        continuar = false;
                        Console.WriteLine("¡Hasta pronto!");
                        break;
                    default:
                        Console.WriteLine("Opción inválida. Intente nuevamente.");
                        break;
                }

                if (continuar)
                {
                    Console.WriteLine("\nPresiona cualquier tecla para continuar...");
                    Console.ReadKey();
                }
            }
        }

        /// <summary>
        /// Permite al usuario definir un AFN-ε de manera interactiva
        /// </summary>
        static void DefinirAFNInteractivo(AFNEpsilon afn)
        {
            Console.WriteLine("=== DEFINIR AFN-ε INTERACTIVAMENTE ===");
            Console.WriteLine("Vamos a definir el quíntuplo (K, Σ, δ, s, F) paso a paso.\n");

            // 1. Estados (K)
            Console.Write("1. Ingrese los estados separados por comas (ej: q0,q1,q2,q3): ");
            string estadosInput = Console.ReadLine();
            string[] estados = estadosInput.Split(',').Select(e => e.Trim()).ToArray();
            bool estadosOK = afn.AgregarEstados(estados);
            Console.WriteLine($"   Estados agregados: {(estadosOK ? "✓" : "✗")}\n");

            // 2. Alfabeto (Σ)
            Console.Write("2. Ingrese los símbolos del alfabeto separados por comas (ej: a,b,c): ");
            string alfabetoInput = Console.ReadLine();
            char[] simbolos = alfabetoInput.Split(',').Select(s => s.Trim()[0]).ToArray();
            bool alfabetoOK = afn.DefinirAlfabeto(simbolos);
            Console.WriteLine($"   Alfabeto definido: {(alfabetoOK ? "✓" : "✗")}\n");

            // 3. Transiciones (δ)
            Console.WriteLine("3. Ingrese las transiciones (formato: origen,simbolo,destino)");
            Console.WriteLine("   Para transiciones εpsilon use '#' como símbolo");
            Console.WriteLine("   Ejemplo: q0,a,q1 o q0,#,q2 (para εpsilon)");
            Console.WriteLine("   Escriba 'fin' cuando termine:");
            
            string transicion;
            while ((transicion = Console.ReadLine()) != "fin")
            {
                if (string.IsNullOrWhiteSpace(transicion)) continue;
                
                string[] partes = transicion.Split(',').Select(p => p.Trim()).ToArray();
                if (partes.Length == 3)
                {
                    bool transicionOK = afn.AgregarTransicion(partes[0], partes[1][0], partes[2]);
                    Console.WriteLine($"   Transición {partes[0]} --{partes[1]}--> {partes[2]}: {(transicionOK ? "✓" : "✗")}");
                }
                else
                {
                    Console.WriteLine("   Formato inválido. Use: origen,simbolo,destino");
                }
            }
            Console.WriteLine();

            // 4. Estado inicial (s)
            Console.Write("4. Ingrese el estado inicial (ej: q0): ");
            string estadoInicial = Console.ReadLine().Trim();
            bool inicialOK = afn.DefinirEstadoInicial(estadoInicial);
            Console.WriteLine($"   Estado inicial definido: {(inicialOK ? "✓" : "✗")}\n");

            // 5. Estados finales (F)
            Console.Write("5. Ingrese los estados finales separados por comas (ej: q3,q4): ");
            string finalesInput = Console.ReadLine();
            string[] estadosFinales = finalesInput.Split(',').Select(e => e.Trim()).ToArray();
            bool finalesOK = afn.DefinirEstadosFinales(estadosFinales);
            Console.WriteLine($"   Estados finales definidos: {(finalesOK ? "✓" : "✗")}\n");

            // Resultado
            Console.WriteLine($"QUÍNTUPLO COMPLETO: {(afn.QuintuploCompleto ? "✓ SÍ" : "✗ NO")}\n");
            
            if (afn.QuintuploCompleto)
            {
                Console.WriteLine(afn.ObtenerInformacionQuintuplo());
            }
        }

        /// <summary>
        /// Permite al usuario evaluar palabras de manera interactiva
        /// </summary>
        static void EvaluarPalabras(AFNEpsilon afn)
        {
            if (!afn.QuintuploCompleto)
            {
                Console.WriteLine("ERROR: Debe definir el AFN-ε completo antes de evaluar palabras.");
                Console.WriteLine("Use la opción 1 para definir el autómata.\n");
                return;
            }

            Console.WriteLine("=== EVALUAR PALABRAS ===");
            Console.WriteLine("Ingrese palabras para evaluar (una por línea)");
            Console.WriteLine("Para palabra vacía, presione Enter sin escribir nada");
            Console.WriteLine("Escriba 'fin' para terminar\n");

            string palabra;
            while ((palabra = Console.ReadLine()) != "fin")
            {
                char resultado = afn.EvaluarPalabra(palabra);
                string palabraStr = string.IsNullOrEmpty(palabra) ? "ε (vacía)" : $"\"{palabra}\"";
                string estadoStr = InterpretarResultado(resultado);
                Console.WriteLine($"Palabra {palabraStr} -> {resultado} ({estadoStr})\n");
            }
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

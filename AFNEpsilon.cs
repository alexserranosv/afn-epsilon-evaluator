using System;
using System.Collections.Generic;
using System.Linq;

namespace AFNEpsilonEvaluator
{
    /// <summary>
    /// Clase principal que implementa un evaluador de expresiones regulares mediante AFN-ε
    /// </summary>
    public class AFNEpsilon
    {
        private Dictionary<string, Estado> _estados;
        private Alfabeto _alfabeto;
        private Estado _estadoInicial;
        private List<Estado> _estadosFinales;
        private List<Transicion> _transiciones;
        private EvaluadorAFN _evaluador;
        private bool _quintupleListo;

        /// <summary>
        /// Constructor de la clase AFN-ε
        /// </summary>
        /// <param name="simboloEpsilon">Símbolo para representar transiciones vacías (por defecto '#')</param>
        public AFNEpsilon(char simboloEpsilon = '#')
        {
            _estados = new Dictionary<string, Estado>();
            _alfabeto = new Alfabeto(simboloEpsilon);
            _estadoInicial = null;
            _estadosFinales = new List<Estado>();
            _transiciones = new List<Transicion>();
            _evaluador = new EvaluadorAFN();
            _quintupleListo = false;
        }

        /// <summary>
        /// Propiedad que indica si el quíntuplo está completo y válido
        /// </summary>
        public bool QuintuploCompleto
        {
            get 
            { 
                VerificarComplecionQuintuplo();
                return _quintupleListo; 
            }
        }

        /// <summary>
        /// Agrega estados al conjunto K del AFN-ε
        /// </summary>
        /// <param name="nombresEstados">Array con los nombres de los estados</param>
        /// <returns>True si todos los estados se agregaron correctamente</returns>
        public bool AgregarEstados(string[] nombresEstados)
        {
            if (nombresEstados == null || nombresEstados.Length == 0)
                return false;

            bool todosAgregados = true;
            foreach (string nombre in nombresEstados)
            {
                if (string.IsNullOrWhiteSpace(nombre))
                {
                    todosAgregados = false;
                    continue;
                }

                if (!_estados.ContainsKey(nombre))
                {
                    _estados[nombre] = new Estado(nombre);
                }
            }

            VerificarComplecionQuintuplo();
            return todosAgregados;
        }

        /// <summary>
        /// Define el alfabeto Σ del AFN-ε
        /// </summary>
        /// <param name="simbolos">Array con los símbolos del alfabeto</param>
        /// <returns>True si todos los símbolos son válidos</returns>
        public bool DefinirAlfabeto(char[] simbolos)
        {
            if (simbolos == null || simbolos.Length == 0)
                return false;

            _alfabeto.Limpiar();
            bool todosValidos = _alfabeto.AgregarSimbolos(simbolos);
            
            VerificarComplecionQuintuplo();
            return todosValidos;
        }

        /// <summary>
        /// Agrega una transición al conjunto Δ del AFN-ε
        /// </summary>
        /// <param name="nombreOrigen">Nombre del estado origen</param>
        /// <param name="simbolo">Símbolo de la transición</param>
        /// <param name="nombreDestino">Nombre del estado destino</param>
        /// <returns>True si la transición es válida y se agregó</returns>
        public bool AgregarTransicion(string nombreOrigen, char simbolo, string nombreDestino)
        {
            if (string.IsNullOrWhiteSpace(nombreOrigen) || string.IsNullOrWhiteSpace(nombreDestino))
                return false;

            if (!_estados.ContainsKey(nombreOrigen) || !_estados.ContainsKey(nombreDestino))
                return false;

            // Verificar que el símbolo sea válido (del alfabeto o épsilon)
            if (simbolo != _alfabeto.ObtenerSimboloEpsilon() && !_alfabeto.ContieneSimboloAlfabeto(simbolo))
                return false;

            Estado estadoOrigen = _estados[nombreOrigen];
            Estado estadoDestino = _estados[nombreDestino];

            Transicion nuevaTransicion = new Transicion(estadoOrigen, simbolo, estadoDestino);
            estadoOrigen.AgregarTransicion(nuevaTransicion);
            _transiciones.Add(nuevaTransicion);

            VerificarComplecionQuintuplo();
            return true;
        }

        /// <summary>
        /// Define el estado inicial s del AFN-ε
        /// </summary>
        /// <param name="nombreEstado">Nombre del estado inicial</param>
        /// <returns>True si el estado existe y se estableció como inicial</returns>
        public bool DefinirEstadoInicial(string nombreEstado)
        {
            if (string.IsNullOrWhiteSpace(nombreEstado) || !_estados.ContainsKey(nombreEstado))
                return false;

            // Limpiar estado inicial anterior
            if (_estadoInicial != null)
            {
                _estadoInicial.EstablecerInicial(false);
            }

            _estadoInicial = _estados[nombreEstado];
            _estadoInicial.EstablecerInicial(true);

            VerificarComplecionQuintuplo();
            return true;
        }

        /// <summary>
        /// Define los estados finales F del AFN-ε
        /// </summary>
        /// <param name="nombresEstados">Array con los nombres de los estados finales</param>
        /// <returns>True si todos los estados existen y se establecieron como finales</returns>
        public bool DefinirEstadosFinales(string[] nombresEstados)
        {
            if (nombresEstados == null || nombresEstados.Length == 0)
                return false;

            // Limpiar estados finales anteriores
            foreach (var estado in _estadosFinales)
            {
                estado.EstablecerFinal(false);
            }
            _estadosFinales.Clear();

            bool todosValidos = true;
            foreach (string nombre in nombresEstados)
            {
                if (string.IsNullOrWhiteSpace(nombre) || !_estados.ContainsKey(nombre))
                {
                    todosValidos = false;
                    continue;
                }

                Estado estado = _estados[nombre];
                estado.EstablecerFinal(true);
                if (!_estadosFinales.Contains(estado))
                {
                    _estadosFinales.Add(estado);
                }
            }

            VerificarComplecionQuintuplo();
            return todosValidos;
        }

        /// <summary>
        /// Evalúa si una palabra es aceptada por el AFN-ε
        /// </summary>
        /// <param name="palabra">Palabra a evaluar</param>
        /// <returns>Resultado de la evaluación: 'e', 'p', 's', 'n'</returns>
        public char EvaluarPalabra(string palabra)
        {
            // Verificar si el quíntuplo está completo
            if (!QuintuploCompleto)
                return 'e'; // Error: quíntuplo incompleto

            // Verificar si la palabra contiene solo símbolos del alfabeto
            if (!_alfabeto.EsPalabraValida(palabra))
                return 'p'; // Palabra contiene símbolos inválidos

            // Evaluar la palabra con el AFN-ε
            bool esAceptada = _evaluador.EvaluarPalabra(palabra, _estadoInicial, _estadosFinales, _alfabeto.ObtenerSimboloEpsilon());

            return esAceptada ? 's' : 'n'; // 's' = satisface, 'n' = no satisface
        }

        /// <summary>
        /// Limpia el quíntuplo y deja el objeto listo para recibir un nuevo autómata
        /// </summary>
        public void LimpiarAutomata()
        {
            _estados.Clear();
            _alfabeto.Limpiar();
            _estadoInicial = null;
            _estadosFinales.Clear();
            _transiciones.Clear();
            _quintupleListo = false;
        }

        /// <summary>
        /// Imprime la tabla de transiciones del autómata
        /// </summary>
        public void ImprimirTablaTransiciones()
        {
            if (_estados.Count == 0)
            {
                Console.WriteLine("No hay estados definidos.");
                return;
            }

            Console.WriteLine("\n=== TABLA DE TRANSICIONES DEL AFN-ε ===");
            Console.WriteLine($"Símbolo épsilon: '{_alfabeto.ObtenerSimboloEpsilon()}'");
            Console.WriteLine($"Alfabeto: {_alfabeto}");
            Console.WriteLine();

            // Encabezados
            List<char> simbolosOrdenados = _alfabeto.ObtenerSimbolos().OrderBy(s => s).ToList();
            simbolosOrdenados.Add(_alfabeto.ObtenerSimboloEpsilon()); // Agregar épsilon al final

            Console.Write("Estado\t");
            foreach (char simbolo in simbolosOrdenados)
            {
                Console.Write($"{simbolo}\t");
            }
            Console.WriteLine();

            Console.WriteLine(new string('-', 8 + simbolosOrdenados.Count * 8));

            // Filas de estados
            foreach (var kvp in _estados.OrderBy(e => e.Key))
            {
                Estado estado = kvp.Value;
                string marcador = "";
                
                if (estado.EsInicial() && estado.EsFinal())
                    marcador = ">*";
                else if (estado.EsInicial())
                    marcador = ">";
                else if (estado.EsFinal())
                    marcador = "*";

                Console.Write($"{marcador}{estado.ObtenerNombre()}\t");

                foreach (char simbolo in simbolosOrdenados)
                {
                    List<Estado> destinos = estado.ObtenerEstadosDestino(simbolo);
                    if (destinos.Count > 0)
                    {
                        string destinosStr = "{" + string.Join(",", destinos.Select(e => e.ObtenerNombre())) + "}";
                        Console.Write($"{destinosStr}\t");
                    }
                    else
                    {
                        Console.Write("∅\t");
                    }
                }
                Console.WriteLine();
            }

            Console.WriteLine("\nLeyenda:");
            Console.WriteLine("> = Estado inicial");
            Console.WriteLine("* = Estado final");
            Console.WriteLine("∅ = Conjunto vacío (sin transiciones)");
        }

        /// <summary>
        /// Obtiene información detallada del quíntuplo
        /// </summary>
        /// <returns>String con la información del quíntuplo</returns>
        public string ObtenerInformacionQuintuplo()
        {
            System.Text.StringBuilder info = new System.Text.StringBuilder();
            
            info.AppendLine("=== INFORMACIÓN DEL QUÍNTUPLO AFN-ε ===");
            info.AppendLine($"K (Estados): {{{string.Join(", ", _estados.Keys.OrderBy(k => k))}}}");
            info.AppendLine($"Σ (Alfabeto): {_alfabeto}");
            info.AppendLine($"s (Estado inicial): {(_estadoInicial?.ObtenerNombre() ?? "No definido")}");
            info.AppendLine($"F (Estados finales): {{{string.Join(", ", _estadosFinales.Select(e => e.ObtenerNombre()).OrderBy(n => n))}}}");
            info.AppendLine($"Δ (Transiciones): {_transiciones.Count} transición(es)");
            info.AppendLine($"Símbolo épsilon: '{_alfabeto.ObtenerSimboloEpsilon()}'");
            info.AppendLine($"Quíntuplo completo: {(QuintuploCompleto ? "Sí" : "No")}");
            
            return info.ToString();
        }

        /// <summary>
        /// Verifica si el quíntuplo está completo y válido
        /// </summary>
        private void VerificarComplecionQuintuplo()
        {
            _quintupleListo = _estados.Count > 0 &&
                             !_alfabeto.EstaVacio() &&
                             _estadoInicial != null &&
                             _estadosFinales.Count > 0 &&
                             _transiciones.Count > 0;
        }
    }
}
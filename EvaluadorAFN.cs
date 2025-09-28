using System.Collections.Generic;
using System.Linq;

namespace AFNEpsilonEvaluator
{
    /// <summary>
    /// Clase que maneja la evaluación de palabras usando el algoritmo AFN-ε
    /// </summary>
    public class EvaluadorAFN
    {
        /// <summary>
        /// Evalúa si una palabra es aceptada por el AFN-ε
        /// </summary>
        /// <param name="palabra">Palabra a evaluar</param>
        /// <param name="estadoInicial">Estado inicial del autómata</param>
        /// <param name="estadosFinales">Lista de estados finales</param>
        /// <param name="simboloEpsilon">Símbolo que representa épsilon</param>
        /// <returns>True si la palabra es aceptada</returns>
        public bool EvaluarPalabra(string palabra, Estado estadoInicial, List<Estado> estadosFinales, char simboloEpsilon)
        {
            // Conjunto inicial: cerradura épsilon del estado inicial
            HashSet<Estado> estadosActuales = CalcularCerraduraEpsilon(new List<Estado> { estadoInicial }, simboloEpsilon);

            // Procesar cada símbolo de la palabra
            foreach (char simbolo in palabra)
            {
                estadosActuales = ProcesarSimbolo(estadosActuales.ToList(), simbolo, simboloEpsilon);
                
                // Si no hay estados alcanzables, la palabra es rechazada
                if (estadosActuales.Count == 0)
                {
                    return false;
                }
            }

            // Verificar si alguno de los estados finales está en el conjunto actual
            return ContieneEstadoFinal(estadosActuales.ToList(), estadosFinales);
        }

        /// <summary>
        /// Calcula la cerradura épsilon de un conjunto de estados
        /// </summary>
        /// <param name="estados">Estados iniciales</param>
        /// <param name="simboloEpsilon">Símbolo épsilon</param>
        /// <returns>Conjunto con la cerradura épsilon</returns>
        public HashSet<Estado> CalcularCerraduraEpsilon(List<Estado> estados, char simboloEpsilon)
        {
            HashSet<Estado> cerradura = new HashSet<Estado>(estados);
            Queue<Estado> cola = new Queue<Estado>(estados);

            while (cola.Count > 0)
            {
                Estado estadoActual = cola.Dequeue();
                List<Estado> transicionesEpsilon = estadoActual.ObtenerTransicionesEpsilon(simboloEpsilon);

                foreach (Estado estadoDestino in transicionesEpsilon)
                {
                    if (!cerradura.Contains(estadoDestino))
                    {
                        cerradura.Add(estadoDestino);
                        cola.Enqueue(estadoDestino);
                    }
                }
            }

            return cerradura;
        }

        /// <summary>
        /// Procesa un símbolo desde un conjunto de estados
        /// </summary>
        /// <param name="estadosActuales">Estados actuales</param>
        /// <param name="simbolo">Símbolo a procesar</param>
        /// <param name="simboloEpsilon">Símbolo épsilon</param>
        /// <returns>Nuevo conjunto de estados después del procesamiento</returns>
        private HashSet<Estado> ProcesarSimbolo(List<Estado> estadosActuales, char simbolo, char simboloEpsilon)
        {
            List<Estado> estadosDestino = new List<Estado>();

            // Para cada estado actual, obtener los estados destino con el símbolo
            foreach (Estado estado in estadosActuales)
            {
                List<Estado> destinos = estado.ObtenerEstadosDestino(simbolo);
                estadosDestino.AddRange(destinos);
            }

            // Calcular cerradura épsilon del conjunto resultado
            return CalcularCerraduraEpsilon(estadosDestino, simboloEpsilon);
        }

        /// <summary>
        /// Verifica si el conjunto contiene algún estado final
        /// </summary>
        /// <param name="estadosActuales">Estados actuales</param>
        /// <param name="estadosFinales">Estados finales del autómata</param>
        /// <returns>True si contiene al menos un estado final</returns>
        private bool ContieneEstadoFinal(List<Estado> estadosActuales, List<Estado> estadosFinales)
        {
            foreach (Estado estadoActual in estadosActuales)
            {
                if (estadosFinales.Contains(estadoActual))
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Obtiene la trayectoria de estados durante la evaluación (para depuración)
        /// </summary>
        /// <param name="palabra">Palabra a evaluar</param>
        /// <param name="estadoInicial">Estado inicial</param>
        /// <param name="simboloEpsilon">Símbolo épsilon</param>
        /// <returns>Lista con la evolución de conjuntos de estados</returns>
        public List<HashSet<Estado>> ObtenerTrayectoria(string palabra, Estado estadoInicial, char simboloEpsilon)
        {
            List<HashSet<Estado>> trayectoria = new List<HashSet<Estado>>();
            
            HashSet<Estado> estadosActuales = CalcularCerraduraEpsilon(new List<Estado> { estadoInicial }, simboloEpsilon);
            trayectoria.Add(new HashSet<Estado>(estadosActuales));

            foreach (char simbolo in palabra)
            {
                estadosActuales = ProcesarSimbolo(estadosActuales.ToList(), simbolo, simboloEpsilon);
                trayectoria.Add(new HashSet<Estado>(estadosActuales));
                
                if (estadosActuales.Count == 0)
                {
                    break;
                }
            }

            return trayectoria;
        }
    }
}
using System.Collections.Generic;
using System.Linq;

namespace AFNEpsilonEvaluator
{
    /// <summary>
    /// Representa el alfabeto de símbolos válidos para el AFN-ε
    /// </summary>
    public class Alfabeto
    {
        private HashSet<char> _simbolos;
        private char _simboloEpsilon;

        /// <summary>
        /// Constructor para crear un nuevo alfabeto
        /// </summary>
        /// <param name="simboloEpsilon">Símbolo que representa la transición vacía (épsilon)</param>
        public Alfabeto(char simboloEpsilon = 'ε')
        {
            _simbolos = new HashSet<char>();
            _simboloEpsilon = simboloEpsilon;
        }

        /// <summary>
        /// Agrega un símbolo al alfabeto si es válido (letra o dígito)
        /// </summary>
        /// <param name="simbolo">Símbolo a agregar</param>
        /// <returns>True si se agregó correctamente, false si no es válido</returns>
        public bool AgregarSimbolo(char simbolo)
        {
            if (EsSimboloValido(simbolo))
            {
                _simbolos.Add(simbolo);
                return true;
            }
            return false;
        }

        /// <summary>
        /// Agrega múltiples símbolos al alfabeto
        /// </summary>
        /// <param name="simbolos">Array de símbolos a agregar</param>
        /// <returns>True si todos los símbolos se agregaron correctamente</returns>
        public bool AgregarSimbolos(char[] simbolos)
        {
            bool todosValidos = true;
            foreach (char simbolo in simbolos)
            {
                if (!AgregarSimbolo(simbolo))
                {
                    todosValidos = false;
                }
            }
            return todosValidos;
        }

        /// <summary>
        /// Verifica si un símbolo pertenece al alfabeto
        /// </summary>
        /// <param name="simbolo">Símbolo a verificar</param>
        /// <returns>True si el símbolo está en el alfabeto</returns>
        public bool ContieneSimboloAlfabeto(char simbolo)
        {
            return _simbolos.Contains(simbolo);
        }

        /// <summary>
        /// Verifica si un símbolo es válido (letra o dígito, no épsilon)
        /// </summary>
        /// <param name="simbolo">Símbolo a verificar</param>
        /// <returns>True si es una letra o dígito válido</returns>
        public bool EsSimboloValido(char simbolo)
        {
            return (char.IsLetter(simbolo) || char.IsDigit(simbolo)) && simbolo != _simboloEpsilon;
        }

        /// <summary>
        /// Verifica si una palabra contiene solo símbolos del alfabeto
        /// </summary>
        /// <param name="palabra">Palabra a verificar</param>
        /// <returns>True si todos los símbolos están en el alfabeto</returns>
        public bool EsPalabraValida(string palabra)
        {
            if (string.IsNullOrEmpty(palabra))
                return true; // Palabra vacía es válida

            foreach (char simbolo in palabra)
            {
                if (!ContieneSimboloAlfabeto(simbolo))
                {
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// Obtiene el símbolo épsilon configurado
        /// </summary>
        /// <returns>Símbolo épsilon</returns>
        public char ObtenerSimboloEpsilon()
        {
            return _simboloEpsilon;
        }

        /// <summary>
        /// Obtiene todos los símbolos del alfabeto
        /// </summary>
        /// <returns>Array con todos los símbolos</returns>
        public char[] ObtenerSimbolos()
        {
            return _simbolos.ToArray();
        }

        /// <summary>
        /// Obtiene la cantidad de símbolos en el alfabeto
        /// </summary>
        /// <returns>Número de símbolos</returns>
        public int ObtenerTamano()
        {
            return _simbolos.Count;
        }

        /// <summary>
        /// Verifica si el alfabeto está vacío
        /// </summary>
        /// <returns>True si no tiene símbolos</returns>
        public bool EstaVacio()
        {
            return _simbolos.Count == 0;
        }

        /// <summary>
        /// Limpia todos los símbolos del alfabeto
        /// </summary>
        public void Limpiar()
        {
            _simbolos.Clear();
        }

        public override string ToString()
        {
            return "Σ = {" + string.Join(", ", _simbolos.OrderBy(s => s)) + "}";
        }
    }
}
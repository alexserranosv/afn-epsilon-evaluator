using System.Collections.Generic;

namespace AFNEpsilonEvaluator
{
    /// <summary>
    /// Representa un estado individual del Autómata Finito No Determinista con transiciones épsilon
    /// </summary>
    public class Estado
    {
        private string _nombre;
        private bool _esInicial;
        private bool _esFinal;
        private List<Transicion> _transiciones;

        /// <summary>
        /// Constructor para crear un nuevo estado
        /// </summary>
        /// <param name="nombre">Nombre único del estado</param>
        /// <param name="esInicial">Indica si es el estado inicial</param>
        /// <param name="esFinal">Indica si es un estado final</param>
        public Estado(string nombre, bool esInicial = false, bool esFinal = false)
        {
            _nombre = nombre;
            _esInicial = esInicial;
            _esFinal = esFinal;
            _transiciones = new List<Transicion>();
        }

        /// <summary>
        /// Obtiene el nombre del estado
        /// </summary>
        public string ObtenerNombre()
        {
            return _nombre;
        }

        /// <summary>
        /// Verifica si el estado es inicial
        /// </summary>
        public bool EsInicial()
        {
            return _esInicial;
        }

        /// <summary>
        /// Verifica si el estado es final
        /// </summary>
        public bool EsFinal()
        {
            return _esFinal;
        }

        /// <summary>
        /// Establece si el estado es inicial
        /// </summary>
        public void EstablecerInicial(bool esInicial)
        {
            _esInicial = esInicial;
        }

        /// <summary>
        /// Establece si el estado es final
        /// </summary>
        public void EstablecerFinal(bool esFinal)
        {
            _esFinal = esFinal;
        }

        /// <summary>
        /// Agrega una transición desde este estado
        /// </summary>
        public void AgregarTransicion(Transicion transicion)
        {
            _transiciones.Add(transicion);
        }

        /// <summary>
        /// Obtiene todas las transiciones desde este estado
        /// </summary>
        public List<Transicion> ObtenerTransiciones()
        {
            return new List<Transicion>(_transiciones);
        }

        /// <summary>
        /// Obtiene los estados destino para un símbolo específico
        /// </summary>
        public List<Estado> ObtenerEstadosDestino(char simbolo)
        {
            List<Estado> estadosDestino = new List<Estado>();
            foreach (var transicion in _transiciones)
            {
                if (transicion.ObtenerSimbolo() == simbolo)
                {
                    estadosDestino.Add(transicion.ObtenerEstadoDestino());
                }
            }
            return estadosDestino;
        }

        /// <summary>
        /// Obtiene los estados destino para transiciones épsilon
        /// </summary>
        public List<Estado> ObtenerTransicionesEpsilon(char simboloEpsilon)
        {
            return ObtenerEstadosDestino(simboloEpsilon);
        }

        /// <summary>
        /// Limpia todas las transiciones del estado
        /// </summary>
        public void LimpiarTransiciones()
        {
            _transiciones.Clear();
        }

        public override string ToString()
        {
            return _nombre;
        }

        public override bool Equals(object obj)
        {
            if (obj is Estado otroEstado)
            {
                return _nombre == otroEstado._nombre;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return _nombre.GetHashCode();
        }
    }
}
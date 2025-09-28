namespace AFNEpsilonEvaluator
{
    /// <summary>
    /// Representa una transición entre dos estados del AFN-ε
    /// </summary>
    public class Transicion
    {
        private Estado _estadoOrigen;
        private char _simbolo;
        private Estado _estadoDestino;

        /// <summary>
        /// Constructor para crear una nueva transición
        /// </summary>
        /// <param name="estadoOrigen">Estado de origen de la transición</param>
        /// <param name="simbolo">Símbolo que activa la transición (puede ser épsilon)</param>
        /// <param name="estadoDestino">Estado de destino de la transición</param>
        public Transicion(Estado estadoOrigen, char simbolo, Estado estadoDestino)
        {
            _estadoOrigen = estadoOrigen;
            _simbolo = simbolo;
            _estadoDestino = estadoDestino;
        }

        /// <summary>
        /// Obtiene el estado origen de la transición
        /// </summary>
        public Estado ObtenerEstadoOrigen()
        {
            return _estadoOrigen;
        }

        /// <summary>
        /// Obtiene el símbolo de la transición
        /// </summary>
        public char ObtenerSimbolo()
        {
            return _simbolo;
        }

        /// <summary>
        /// Obtiene el estado destino de la transición
        /// </summary>
        public Estado ObtenerEstadoDestino()
        {
            return _estadoDestino;
        }

        /// <summary>
        /// Verifica si esta transición es una transición épsilon
        /// </summary>
        /// <param name="simboloEpsilon">Símbolo que representa épsilon</param>
        public bool EsTransicionEpsilon(char simboloEpsilon)
        {
            return _simbolo == simboloEpsilon;
        }

        /// <summary>
        /// Verifica si esta transición se activa con el símbolo dado
        /// </summary>
        /// <param name="simbolo">Símbolo a verificar</param>
        public bool SeActivaCon(char simbolo)
        {
            return _simbolo == simbolo;
        }

        public override string ToString()
        {
            return $"{_estadoOrigen} --{_simbolo}--> {_estadoDestino}";
        }

        public override bool Equals(object obj)
        {
            if (obj is Transicion otraTransicion)
            {
                return _estadoOrigen.Equals(otraTransicion._estadoOrigen) &&
                       _simbolo == otraTransicion._simbolo &&
                       _estadoDestino.Equals(otraTransicion._estadoDestino);
            }
            return false;
        }

        public override int GetHashCode()
        {
            return (_estadoOrigen.GetHashCode() ^ _simbolo.GetHashCode() ^ _estadoDestino.GetHashCode());
        }
    }
}
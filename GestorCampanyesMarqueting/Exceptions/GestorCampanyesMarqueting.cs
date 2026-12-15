namespace GestorCampanyesMarqueting.Exceptions
{
    public class GestorCampanyesMarqueting
    {
        // 404: no existeix la campanya
        public class CampanyaNoTrobadaException : Exception
        {
            public CampanyaNoTrobadaException(Guid id)
                : base($"No existeix cap campanya amb l'id '{id}'.") { }
        }

        // 400: l'estat demanat no es pot posar manualment
        public class EstatNoValidException : Exception
        {
            public EstatNoValidException(string missatge) : base(missatge) { }
        }

        // 409: la regla de negoci no permet l'operació
        public class OperacioNoPermesaException : Exception
        {
            public OperacioNoPermesaException(string missatge) : base(missatge) { }
        }
    }
}

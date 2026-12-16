namespace GestorCampanyesMarqueting.Exceptions
{
    public class ImportNoValidException : Exception
    {
        public ImportNoValidException(string missatge) : base(missatge) { }
    }
}

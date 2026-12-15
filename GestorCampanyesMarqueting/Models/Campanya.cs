namespace GestorCampanyesMarqueting.Models
{
    public class Campanya
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public required string Nom { get; set; }
        public decimal PressupostTotal { get; set; }
        public decimal PressupostConsumit { get; set; } = 0;
        public DateTime DataInici { get; set; }
        public DateTime DataFi { get; set; }
        public EstatCampanya Estat { get; set; } = EstatCampanya.Esborrany;
    }
}

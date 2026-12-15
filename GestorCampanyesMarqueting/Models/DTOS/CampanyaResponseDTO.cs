namespace GestorCampanyesMarqueting.Models.DTOS
{
    public class CampanyaResponseDTO
    {
        public Guid Id { get; set; }
        public required string Nom { get; set; }
        public decimal PressupostTotal { get; set; }
        public decimal PressupostConsumit { get; set; }
        public DateTime DataInici { get; set; }
        public DateTime DataFi { get; set; }
        public EstatCampanya Estat { get; set; }
    }
}

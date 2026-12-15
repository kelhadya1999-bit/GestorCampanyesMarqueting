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

        //Mapper from CampanyaResponseDTO to Campanya
        public static CampanyaResponseDTO ConvertirAcampanyaResponseDTO(Campanya campanya)
        {
            return new CampanyaResponseDTO
            {
                Id = campanya.Id,
                Nom = campanya.Nom,
                PressupostTotal = campanya.PressupostTotal,
                PressupostConsumit = campanya.PressupostConsumit,
                DataInici = campanya.DataInici,
                DataFi = campanya.DataFi,
                Estat = campanya.Estat
            };
        }

    }
}

using System.ComponentModel.DataAnnotations;

namespace GestorCampanyesMarqueting.Models.DTOS
{
    public class CampanyaRequestDto
    {
        [Required(ErrorMessage = "El nom és obligatori.")]
        [MinLength(3, ErrorMessage = "El nom ha de tenir com a mínim 3 caràcters.")]
        public required string Nom { get; set; }

        public required decimal PressupostTotal { get; set; }
        public required DateTime DataInici { get; set; }
        public required DateTime DataFi { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext context)
        {
            if (PressupostTotal <= 0)
                yield return new ValidationResult(
                    "El pressupost total ha de ser més gran que 0.",
                    [nameof(PressupostTotal)]);

            if (DataFi <= DataInici)
                yield return new ValidationResult(
                    "La data de fi ha de ser posterior a la data d'inici.",
                    [nameof(DataFi)]);
        }
    }
}

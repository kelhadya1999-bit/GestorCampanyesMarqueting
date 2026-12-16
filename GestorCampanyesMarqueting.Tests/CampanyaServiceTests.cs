using GestorCampanyesMarqueting.Exceptions;
using GestorCampanyesMarqueting.Models;
using GestorCampanyesMarqueting.Services;
using Microsoft.Extensions.Time.Testing;
using static GestorCampanyesMarqueting.Exceptions.GestorCampanyesMarqueting;

namespace GestorCampanyesMarqueting.Tests
{
    public class CampanyaServiceTests
    {
        // "Ara" fix per a tots els tests
        private static readonly DateTimeOffset Ara = new(2026, 12, 16, 12, 0, 0, TimeSpan.Zero);

        private readonly FakeTimeProvider _temps = new(Ara);
        private readonly FakeCampanyaRepository _repository = new();
        private readonly CampanyaService _servei;

        public CampanyaServiceTests()
        {
            _servei = new CampanyaService(_repository, _temps);
        }

        // Crea una campanya vigent per defecte (de 10 dies abans a 10 dies després d'"ara")
        private Campanya CrearCampanya(
            EstatCampanya estat = EstatCampanya.Esborrany,
            decimal total = 100m,
            decimal consumit = 0m,
            DateTime? dataInici = null,
            DateTime? dataFi = null)
        {
            var campanya = new Campanya
            {
                Id = Guid.NewGuid(),
                Nom = "Campanya de prova",
                PressupostTotal = total,
                PressupostConsumit = consumit,
                DataInici = dataInici ?? Ara.UtcDateTime.AddDays(-10),
                DataFi = dataFi ?? Ara.UtcDateTime.AddDays(10),
                Estat = estat
            };
            _repository.Afegir(campanya);
            return campanya;
        }

        // ---------- CANVIAR ESTAT ----------

        [Fact]
        public async Task CanviarEstat_ActivarCampanyaValida_PassaAActiva()
        {
            var campanya = CrearCampanya(EstatCampanya.Esborrany);

            await _servei.CanviarEstatAsync(campanya.Id, EstatCampanya.Activa);

            Assert.Equal(EstatCampanya.Activa, campanya.Estat);
            Assert.Equal(1, _repository.SaveChangesCridades);
        }

        [Fact]
        public async Task CanviarEstat_PausarCampanyaActiva_PassaAPausada()
        {
            var campanya = CrearCampanya(EstatCampanya.Activa);

            await _servei.CanviarEstatAsync(campanya.Id, EstatCampanya.Pausada);

            Assert.Equal(EstatCampanya.Pausada, campanya.Estat);
        }

        [Fact]
        public async Task CanviarEstat_CampanyaInexistent_LlencaNoTrobada()
        {
            await Assert.ThrowsAsync<CampanyaNoTrobadaException>(
                () => _servei.CanviarEstatAsync(Guid.NewGuid(), EstatCampanya.Activa));
        }

        [Theory]
        [InlineData(EstatCampanya.Activa)]
        [InlineData(EstatCampanya.Pausada)]
        public async Task CanviarEstat_CampanyaFinalitzada_NoPotCanviar(EstatCampanya nouEstat)
        {
            var campanya = CrearCampanya(EstatCampanya.Finalitzada);

            await Assert.ThrowsAsync<OperacioNoPermesaException>(
                () => _servei.CanviarEstatAsync(campanya.Id, nouEstat));

            Assert.Equal(EstatCampanya.Finalitzada, campanya.Estat);
            Assert.Equal(0, _repository.SaveChangesCridades);
        }

        [Theory]
        [InlineData(EstatCampanya.Esborrany)]
        [InlineData(EstatCampanya.Finalitzada)]
        public async Task CanviarEstat_EstatNoManual_LlencaEstatNoValid(EstatCampanya nouEstat)
        {
            var campanya = CrearCampanya(EstatCampanya.Activa);

            await Assert.ThrowsAsync<EstatNoValidException>(
                () => _servei.CanviarEstatAsync(campanya.Id, nouEstat));

            Assert.Equal(EstatCampanya.Activa, campanya.Estat);
        }

        [Fact]
        public async Task CanviarEstat_ActivarAmbDataFiPassada_LlencaOperacioNoPermesa()
        {
            var campanya = CrearCampanya(dataFi: Ara.UtcDateTime.AddSeconds(-1));

            await Assert.ThrowsAsync<OperacioNoPermesaException>(
                () => _servei.CanviarEstatAsync(campanya.Id, EstatCampanya.Activa));
        }

        [Fact]
        public async Task CanviarEstat_ActivarAmbDataFiIgualAAra_Permet()
        {
            // La dataFi "ja ha passat" només si és anterior a l'hora actual
            var campanya = CrearCampanya(dataFi: Ara.UtcDateTime);

            await _servei.CanviarEstatAsync(campanya.Id, EstatCampanya.Activa);

            Assert.Equal(EstatCampanya.Activa, campanya.Estat);
        }

        [Fact]
        public async Task CanviarEstat_ActivarAmbPressupostEsgotat_LlencaOperacioNoPermesa()
        {
            var campanya = CrearCampanya(EstatCampanya.Pausada, total: 100m, consumit: 100m);

            await Assert.ThrowsAsync<OperacioNoPermesaException>(
                () => _servei.CanviarEstatAsync(campanya.Id, EstatCampanya.Activa));

            Assert.Equal(EstatCampanya.Pausada, campanya.Estat);
        }

        // ---------- CONSUMIR PRESSUPOST ----------

        [Fact]
        public async Task Consumir_ImportValid_AcumulaIGuarda()
        {
            var campanya = CrearCampanya(EstatCampanya.Activa);

            await _servei.ConsumirPressupostAsync(campanya.Id, 25.50m);

            Assert.Equal(25.50m, campanya.PressupostConsumit);
            Assert.Equal(EstatCampanya.Activa, campanya.Estat);
            Assert.Equal(1, _repository.SaveChangesCridades);
        }

        [Fact]
        public async Task Consumir_ConsumIgualAlTotal_FinalitzaLaCampanya()
        {
            var campanya = CrearCampanya(EstatCampanya.Activa, total: 100m, consumit: 75m);

            await _servei.ConsumirPressupostAsync(campanya.Id, 25m);

            Assert.Equal(100m, campanya.PressupostConsumit);
            Assert.Equal(EstatCampanya.Finalitzada, campanya.Estat);
        }

        [Fact]
        public async Task Consumir_SuperaElPressupost_RebutjaTotLImport()
        {
            var campanya = CrearCampanya(EstatCampanya.Activa, total: 100m, consumit: 90m);

            await Assert.ThrowsAsync<OperacioNoPermesaException>(
                () => _servei.ConsumirPressupostAsync(campanya.Id, 10.01m));

            // No es consumeix res, ni la part que quedava
            Assert.Equal(90m, campanya.PressupostConsumit);
            Assert.Equal(EstatCampanya.Activa, campanya.Estat);
            Assert.Equal(0, _repository.SaveChangesCridades);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-5)]
        public async Task Consumir_ImportNoPositiu_LlencaImportNoValid(double import)
        {
            var campanya = CrearCampanya(EstatCampanya.Activa);

            await Assert.ThrowsAsync<ImportNoValidException>(
                () => _servei.ConsumirPressupostAsync(campanya.Id, (decimal)import));

            Assert.Equal(0m, campanya.PressupostConsumit);
        }

        [Fact]
        public async Task Consumir_MesDeDosDecimals_LlencaImportNoValid()
        {
            var campanya = CrearCampanya(EstatCampanya.Activa);

            await Assert.ThrowsAsync<ImportNoValidException>(
                () => _servei.ConsumirPressupostAsync(campanya.Id, 10.555m));
        }

        [Fact]
        public async Task Consumir_CampanyaInexistent_LlencaNoTrobada()
        {
            await Assert.ThrowsAsync<CampanyaNoTrobadaException>(
                () => _servei.ConsumirPressupostAsync(Guid.NewGuid(), 10m));
        }

        [Theory]
        [InlineData(EstatCampanya.Esborrany)]
        [InlineData(EstatCampanya.Pausada)]
        [InlineData(EstatCampanya.Finalitzada)]
        public async Task Consumir_CampanyaNoActiva_LlencaOperacioNoPermesa(EstatCampanya estat)
        {
            var campanya = CrearCampanya(estat);

            await Assert.ThrowsAsync<OperacioNoPermesaException>(
                () => _servei.ConsumirPressupostAsync(campanya.Id, 10m));

            Assert.Equal(0m, campanya.PressupostConsumit);
        }

        [Fact]
        public async Task Consumir_AbansDeDataInici_LlencaOperacioNoPermesa()
        {
            var campanya = CrearCampanya(EstatCampanya.Activa,
                dataInici: Ara.UtcDateTime.AddDays(1),
                dataFi: Ara.UtcDateTime.AddDays(30));

            await Assert.ThrowsAsync<OperacioNoPermesaException>(
                () => _servei.ConsumirPressupostAsync(campanya.Id, 10m));
        }

        [Fact]
        public async Task Consumir_DespresDeDataFi_LlencaOperacioNoPermesa()
        {
            var campanya = CrearCampanya(EstatCampanya.Activa,
                dataInici: Ara.UtcDateTime.AddDays(-30),
                dataFi: Ara.UtcDateTime.AddDays(-1));

            await Assert.ThrowsAsync<OperacioNoPermesaException>(
                () => _servei.ConsumirPressupostAsync(campanya.Id, 10m));
        }

        [Fact]
        public async Task Consumir_ExactamentALaDataIniciIFi_Permet()
        {
            // Els extrems del període són inclusius
            var campanya = CrearCampanya(EstatCampanya.Activa,
                dataInici: Ara.UtcDateTime,
                dataFi: Ara.UtcDateTime);

            await _servei.ConsumirPressupostAsync(campanya.Id, 10m);

            Assert.Equal(10m, campanya.PressupostConsumit);
        }
    }
}
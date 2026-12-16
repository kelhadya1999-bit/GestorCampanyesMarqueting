# Gestor de Campanyes de Màrqueting

Aplicació per crear, activar i monitoritzar campanyes publicitàries. Cada campanya té un pressupost màxim i un període de vigència; a mesura que es registren interaccions (clics o conversions), el pressupost es va consumint fins que s'esgota o la campanya caduca.

El projecte té dues parts:

- **API REST** amb .NET 10 (ASP.NET Core Web API, EF Core i SQLite en memòria)
- **Frontend** amb Angular, per gestionar les campanyes des del navegador

---

## Funcionalitats

- Crear campanyes amb nom, pressupost i període de vigència
- Llistar campanyes, amb filtre opcional per estat
- Activar i pausar campanyes
- Registrar consums de pressupost, amb finalització automàtica quan s'esgota
- Missatges d'error clars quan una operació no està permesa

---

## Model de dades: `Campanya`

| Camp | Tipus | Descripció |
|---|---|---|
| `id` | GUID | Identificador únic |
| `nom` | text | Obligatori, mínim 3 caràcters |
| `pressupostTotal` | decimal | Estrictament positiu (> 0) |
| `pressupostConsumit` | decimal | Comença a 0 |
| `dataInici` | data ISO 8601 | Inici de vigència |
| `dataFi` | data ISO 8601 | Final de vigència, estrictament posterior a `dataInici` |
| `estat` | text | `ESBORRANY`, `ACTIVA`, `PAUSADA` o `FINALITZADA` |

---

## API

| Mètode | Ruta | Descripció |
|---|---|---|
| `POST` | `/campaigns` | Crear una campanya |
| `GET` | `/campaigns` | Llistar campanyes (filtre opcional `?estat=ACTIVA`) |
| `GET` | `/campaigns/{id}` | Obtenir una campanya |
| `PATCH` | `/campaigns/{id}/status` | Activar o pausar una campanya |
| `POST` | `/campaigns/{id}/consume` | Registrar un consum de pressupost |

### Crear una campanya — `POST /campaigns`

```json
{
  "nom": "Campanya Estiu 2026",
  "pressupostTotal": 1500.00,
  "dataInici": "2026-06-01T00:00:00Z",
  "dataFi": "2026-08-31T23:59:59Z"
}
```

- Es crea sempre en estat `ESBORRANY` i amb `pressupostConsumit = 0`.
- La `dataFi` ha de ser estrictament posterior a la `dataInici`.
- El `pressupostTotal` ha de ser més gran que 0.

| Codi | Quan |
|---|---|
| `201` | Campanya creada |
| `400` | Dates incorrectes, pressupost ≤ 0, nom de menys de 3 caràcters o dades mal formades |

### Llistar campanyes — `GET /campaigns?estat=ACTIVA`

Sense el paràmetre `estat` retorna totes les campanyes. Una llista buida retorna `200` amb `[]`.

### Canviar l'estat — `PATCH /campaigns/{id}/status`

```json
{ "estat": "ACTIVA" }
```

- Només es pot passar manualment a `ACTIVA` o `PAUSADA`.
- No es pot activar si la `dataFi` ja ha passat o si `pressupostConsumit >= pressupostTotal`.
- Una campanya `FINALITZADA` no pot canviar d'estat.

| Codi | Quan |
|---|---|
| `200` | Canvi fet; retorna la campanya actualitzada |
| `400` | Estat no permès manualment (`ESBORRANY`, `FINALITZADA`) o inexistent |
| `404` | La campanya no existeix |
| `409` | Campanya finalitzada, caducada o sense pressupost |

### Registrar un consum — `POST /campaigns/{id}/consume`

```json
{ "import": 25.50 }
```

- L'import ha de ser més gran que 0 i tenir com a màxim 2 decimals.
- La campanya ha d'estar `ACTIVA` i la data actual ha d'estar entre `dataInici` i `dataFi` (extrems inclosos).
- Si el consum faria superar el `pressupostTotal`, es rebutja sencer.
- Si el `pressupostConsumit` arriba exactament al `pressupostTotal`, la campanya passa automàticament a `FINALITZADA`.

| Codi | Quan |
|---|---|
| `200` | Consum registrat; retorna la campanya actualitzada |
| `400` | Import ≤ 0 o amb més de 2 decimals |
| `404` | La campanya no existeix |
| `409` | Campanya no activa, fora del període o consum superior al pressupost |

### Format dels errors

Tots els errors tenen el mateix format (`ProblemDetails`), amb el motiu a `detail`:

```json
{
  "status": 409,
  "title": "Operació no permesa",
  "detail": "El consum supera el pressupost total de la campanya."
}
```

---

## 🛠 Com executar el projecte

**Requisits previs**

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Node.js](https://nodejs.org/) (versió LTS) i npm

**Estructura del repositori**

```
GestorCampanyesMarqueting/
├── GestorCampanyesMarqueting/          → API REST (.NET 10)
├── GestorCampanyesMarqueting.Tests/    → Tests unitaris (xUnit)
├── gestor-campanyes-web/               → Frontend (Angular)
└── GestorCampanyesMarqueting.slnx
```

**1. Arrencar l'API** (des de l'arrel del repositori)

```bash
dotnet dev-certs https --trust        # només la primera vegada
dotnet run --project GestorCampanyesMarqueting --launch-profile https
```

- API: `https://localhost:7116`
- Swagger UI: `https://localhost:7116/swagger`

També es pot arrencar des de Visual Studio amb el perfil **https** (F5).

> La base de dades és SQLite en memòria: les dades es perden en aturar l'API.

**2. Arrencar el frontend** (en un altre terminal, amb l'API en marxa)

```bash
cd gestor-campanyes-web
npm install
npm start
```

- Aplicació: `http://localhost:4200`

El frontend crida l'API a `https://localhost:7116`. L'API només accepta peticions CORS des de `http://localhost:4200`.

---

## 🧪 Com executar els tests

Des de l'arrel del repositori:

```bash
dotnet test
```

O des de Visual Studio: **Prova > Explorador de proves > Executar totes les proves**.

Hi ha **23 tests unitaris** (xUnit) sobre `CampanyaService`, que és on hi ha les regles de negoci. Fan servir:

- **`FakeCampanyaRepository`**: repositori en memòria, perquè els tests no depenguin de la base de dades.
- **`FakeTimeProvider`**: fixa la data actual per provar els casos de dates.

| Operació | Casos provats |
|---|---|
| Canvi d'estat | Activar i pausar · campanya inexistent · `FINALITZADA` no pot canviar · no es pot passar manualment a `ESBORRANY` ni a `FINALITZADA` · no es pot activar amb `dataFi` passada · sí es pot activar amb `dataFi` igual a ara · no es pot activar amb el pressupost esgotat |
| Consum | Acumula l'import · finalitza quan s'iguala el total · rebutja tot l'import si se supera · import 0 o negatiu · més de 2 decimals · campanya inexistent · campanya no activa · abans de `dataInici` · després de `dataFi` · extrems del període inclosos |

En els casos d'error, els tests comproven també que no es guarda cap canvi.

---

## 🏛 Decisions d'arquitectura i disseny

### Backend

Arquitectura en capes, cadascuna amb una sola responsabilitat:

```
Controllers  →  Services  →  Repositoris  →  CampanyesDbContext (EF Core + SQLite en memòria)
```

| Capa | Responsabilitat |
|---|---|
| `Controllers` | Rep la petició HTTP, crida el servei o el repositori i retorna la resposta. Sense `try/catch`. |
| `Services` | Regles de negoci del canvi d'estat i del consum. Llença excepcions pròpies quan una regla no es compleix. |
| `Repositoris` | Accés a dades (llegir, afegir, guardar). No pren decisions de negoci. La interfície `ICampanyaRepository` permet substituir-lo als tests. |
| `Exceptions` | Excepcions pròpies i `GestorExcepcionsGlobal`, que les converteix en codis HTTP. |
| `Models` | Entitat `Campanya`, enum `EstatCampanya` i DTOs. |

- **DTOs separats de l'entitat.** El client no pot enviar `estat` ni `pressupostConsumit` en crear una campanya: els valors inicials els posa el servidor.
- **Gestor global d'excepcions amb `ProblemDetails`.** Tots els errors tenen el mateix format i els controladors queden nets. Codis: `400` per a dades no vàlides, `404` si la campanya no existeix i `409` si una regla de negoci no permet l'operació.
- **`TimeProvider` en lloc de `DateTime.UtcNow`**, perquè els tests puguin fixar la data.
- **Estats com a text en majúscules** (`"ACTIVA"`), no com a número, perquè l'API no depengui de l'ordre de l'enum.
- **`decimal` per als imports**, perquè la comparació amb el pressupost total sigui exacta.
- **El consum i el canvi a `FINALITZADA` es guarden en una sola operació**, perquè una campanya no quedi mai amb el pressupost esgotat i encara activa.
- **Interval de vigència inclusiu** (`dataInici <= ara <= dataFi`), aplicat igual a l'activació i al consum.
- **El nom de la campanya no és únic.**

### Frontend

- Components standalone amb **signals** i el control de flux `@if` / `@for`.
- **`CampanyaService`**: un mètode per a cada endpoint, amb tipus TypeScript que reflecteixen els DTOs de l'API.
- **`llista-campanyes`**: llistat amb filtre per estat, barra de pressupost consumit i accions (activar, pausar, consumir). Només es mostren les accions permeses per l'estat de cada campanya; l'API continua validant-ho tot.
- **`crear-campanya`**: formulari reactiu amb validacions bàsiques (nom de mínim 3 caràcters, pressupost > 0). La regla de les dates la valida l'API, per no duplicar-la.
- Els errors es mostren a partir del camp `detail` de la resposta de l'API.

---

## 🚀 Millores futures

- **Concurrència en el consum.** Dos consums simultanis sobre la mateixa campanya podrien llegir el mateix `pressupostConsumit` i perdre'n un.
- **Finalitzar les campanyes caducades.** Una campanya `ACTIVA` amb `dataFi` passada continua `ACTIVA` (tot i que no admet consums). Es podria resoldre amb un procés en segon pla (`BackgroundService`).
- **Base de dades persistent:** SQL Server o PostgreSQL.
- **Moure les validacions del POST al servei**, perquè totes les regles de negoci estiguin al mateix lloc.
- **Tests d'integració** amb `WebApplicationFactory` per provar els endpoints de punta a punta, i tests dels components d'Angular.
- **Alt volum de trànsit:** l'API no està preparada per a un trànsit elevat; caldria paginació, índexs i caché de lectura, entre altres coses.
- **Seguretat i operació:** autenticació i autorització, i limitació de peticions al consum.
---

## 🤖 Prompts utilitzats

El desenvolupament s'ha fet amb el suport d'IA (Claude), avançant pas a pas i revisant cada proposta abans d'aplicar-la. Cada pas s'ha provat a Swagger o al navegador abans de fer commit.


1. Començo un projecte nou: una API REST amb C# i .NET 10 i un frontend en Angular, amb les dades en memòria. Aconsella'm si utilitzar H2, SQLite o una altra opció més adequada. Et passo els requisits: dona'm l'estructura del projecte i els fitxers que ha de contenir, amb el codi llegible en català i ordenat.
2. Les classes `Campanya` i `EstatCampanya` ja estan creades, juntament amb els DTOs, el controlador i el DbContext. Quin seria el següent pas? Aquest és l'enunciat del projecte: [enunciat]
3. Trec la comprovació del nom, perquè l'enunciat no la demana.
4. El `POST` de campanya dona l'error `System.InvalidOperationException: No route matches the supplied values`. Què el provoca i com el soluciono?
5. Ja tinc fet:
   * L'entitat `Campanya` i l'enum `EstatCampanya`.
   * Els DTO `CampanyaRequestDto`, `CampanyaResponseDTO` i `CanviEstatRequestDto`.
   * El repositori amb `GetAllAsync(estat)`, `AddAsync`, `GetCampanyaByIdAsync`, `GetEntitatByIdAsync` i `SaveChangesAsync`.
   * El controlador amb `GET /campaigns` (amb filtre opcional per estat), `GET /campaigns/{id}` i `POST /campaigns`.

   Vull implementar l'endpoint `PATCH /campaigns/{id}/status` aplicant les regles de negoci a la capa de serveis, tenint en compte que, quan el backend funcioni, s'hi connectarà Angular. Les regles són:
   * Manualment només es pot passar a `ACTIVA` o `PAUSADA`.
   * No es pot activar si la `dataFi` ja ha passat o si `pressupostConsumit >= pressupostTotal`.
   * Una campanya `FINALITZADA` no pot tornar a canviar d'estat.

   Ja tinc la interfície `ICampanyaService` i la classe `CampanyaService` a la carpeta `Services`. El control d'excepcions ha d'anar en una classe a part. Indica'm el codi HTTP de cada escenari possible, explica'm els passos a seguir i dona'm cada fitxer complet. De moment no facis l'endpoint.
6. Per què va a la carpeta `Services` i no a `Repositoris`?
7. T'adjunto el `PATCH` que he fet. L'estat és un enum: revisa si és correcte.
8. Vull que Swagger mostri l'estat com a text (`"ACTIVA"`) en lloc de com a número (`0`).
9. El `PATCH` està provat i funciona: modifica l'estat correctament enviant-lo com a text i les excepcions salten quan toca. Revisa el meu codi i digues-me si hi ha alguna cosa a millorar.
10. Abans d'implementar el consum de pressupost (`POST /campaigns/{id}/consume`), què hauria de tenir en compte? T'adjunto els requisits.
11. No ho compliquis: segueix la mateixa estructura que fins ara. De moment no apliquem res d'Angular, només preparem el codi perquè sigui tan compatible com sigui possible.
12. L'API ja està acabada. Implementa Angular de la manera més simple possible, modificant el meu codi el mínim. Si cal canviar alguna cosa, explica'm el motiu.
13. He creat el projecte d'Angular, però la carpeta `src` no apareix a l'Explorador de solucions de Visual Studio.
14. A `app.ts` em surt l'error `Cannot find module './services/campanya.service'`. Què falta?
15. La consola del navegador mostra `ERR_CONNECTION_REFUSED` en cridar l'API. Per què Angular no hi pot connectar?
16. Organitza el frontend en components: crea `llista-campanyes` amb els seus fitxers i deixa `app` només amb el títol i el component.
17. Afegeix les accions per activar, pausar i consumir pressupost, i el formulari per crear campanyes. Si l'API retorna un error, mostra el missatge en vermell a la pantalla.
18. Després de canviar els noms dels fitxers, Angular mostra l'error `NG2008: Could not find template file`. Com ho arreglo?
19. L'error no indica que el motiu és que la data d'inici no pot ser igual a la de finalització.
20. Dona'm un disseny visualment més atractiu però senzill. Ensenya-me'n una imatge abans de passar al codi.
21. Genera tests unitaris i d'integració per garantir que es compleixen les regles de negoci.
22. Genera un README detallat amb tot el que cal instal·lar, com arrencar el projecte i com comprovar-ne el funcionament, i assegura't que compleix les condicions de l'enunciat.

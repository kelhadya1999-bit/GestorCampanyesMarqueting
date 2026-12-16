export type EstatCampanya = 'ESBORRANY' | 'ACTIVA' | 'PAUSADA' | 'FINALITZADA';

export interface Campanya {
  id: string;
  nom: string;
  pressupostTotal: number;
  pressupostConsumit: number;
  dataInici: string;
  dataFi: string;
  estat: EstatCampanya;
}

// El que s'envia en crear (sense estat ni pressupost consumit)
export interface CrearCampanyaRequest {
  nom: string;
  pressupostTotal: number;
  dataInici: string;
  dataFi: string;
}

// Format dels errors de l'API (ProblemDetails)
export interface ProblemDetails {
  status: number;
  title: string;
  detail: string;
}

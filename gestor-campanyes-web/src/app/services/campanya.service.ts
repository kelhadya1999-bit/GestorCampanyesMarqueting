import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { Campanya, CrearCampanyaRequest, EstatCampanya } from '../models/campanya.model';

@Injectable({ providedIn: 'root' })
export class CampanyaService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = 'https://localhost:7116/campaigns';

  // POST /campaigns
  crear(campanya: CrearCampanyaRequest): Observable<Campanya> {
    return this.http.post<Campanya>(this.apiUrl, campanya);
  }

  // GET /campaigns?estat=ACTIVA
  llistar(estat?: EstatCampanya): Observable<Campanya[]> {
    let params = new HttpParams();
    if (estat) {
      params = params.set('estat', estat);
    }
    return this.http.get<Campanya[]>(this.apiUrl, { params });
  }

  // GET /campaigns/{id}
  obtenir(id: string): Observable<Campanya> {
    return this.http.get<Campanya>(`${this.apiUrl}/${id}`);
  }

  // PATCH /campaigns/{id}/status (només ACTIVA o PAUSADA)
  canviarEstat(id: string, estat: 'ACTIVA' | 'PAUSADA'): Observable<Campanya> {
    return this.http.patch<Campanya>(`${this.apiUrl}/${id}/status`, { estat });
  }

  // POST /campaigns/{id}/consume
  consumir(id: string, importConsum: number): Observable<Campanya> {
    return this.http.post<Campanya>(`${this.apiUrl}/${id}/consume`, { import: importConsum });
  }
}

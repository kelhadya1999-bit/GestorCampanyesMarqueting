import { Component, inject, signal } from '@angular/core';
import { DatePipe, DecimalPipe, TitleCasePipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { CampanyaService } from '../../services/campanya.service';
import { Campanya, EstatCampanya } from '../../models/campanya.model';
import { CrearCampanya } from '../crear-campanya/crear-campanya';


@Component({
  selector: 'app-llista-campanyes',
  imports: [DatePipe, DecimalPipe, TitleCasePipe, CrearCampanya],
  templateUrl: './llista-campanyes.html',
  styleUrl: './llista-campanyes.css'
})
export class LlistaCampanyes {
  private readonly campanyaService = inject(CampanyaService);

  protected readonly campanyes = signal<Campanya[]>([]);
  protected readonly filtreEstat = signal<EstatCampanya | ''>('');
  protected readonly carregant = signal(false);
  protected readonly missatgeError = signal<string | null>(null);

  protected readonly estats: EstatCampanya[] = ['ESBORRANY', 'ACTIVA', 'PAUSADA', 'FINALITZADA'];

  constructor() {
    this.carregar();
  }

  // Quan es canvia el desplegable
  protected canviarFiltre(valor: string): void {
    this.filtreEstat.set(valor as EstatCampanya | '');
    this.carregar();
  }

  // Demana les campanyes a l'API (amb filtre o sense)
  protected carregar(): void {
    this.carregant.set(true);
    this.missatgeError.set(null);

    const estat = this.filtreEstat() || undefined;

    this.campanyaService.llistar(estat).subscribe({
      next: campanyes => {
        this.campanyes.set(campanyes);
        this.carregant.set(false);
      },
      error: (err: HttpErrorResponse) => {
        this.missatgeError.set(err.error?.detail ?? "No s'ha pogut connectar amb l'API.");
        this.carregant.set(false);
      }
    });
  }

  // Activar o pausar (PATCH /status)
  protected canviarEstat(campanya: Campanya, estat: 'ACTIVA' | 'PAUSADA'): void {
    this.missatgeError.set(null);

    this.campanyaService.canviarEstat(campanya.id, estat).subscribe({
      next: () => this.carregar(),
      error: (err: HttpErrorResponse) => this.mostrarError(err)
    });
  }

  // Consumir pressupost (POST /consume)
  protected consumir(campanya: Campanya, valor: string): void {
    this.missatgeError.set(null);

    this.campanyaService.consumir(campanya.id, Number(valor)).subscribe({
      next: () => this.carregar(),
      error: (err: HttpErrorResponse) => this.mostrarError(err)
    });
  }

  // Mostra el missatge que envia l'API (ProblemDetails)
  private mostrarError(err: HttpErrorResponse): void {
    if (err.status === 0) {
      this.missatgeError.set("No s'ha pogut connectar amb l'API.");
      return;
    }
    this.missatgeError.set(err.error?.detail ?? err.error?.title ?? 'Error inesperat.');
  }
}

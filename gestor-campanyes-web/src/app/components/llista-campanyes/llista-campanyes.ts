import { Component, inject, signal } from '@angular/core';
import { DatePipe, DecimalPipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { CampanyaService } from '../../services/campanya.service';
import { Campanya, EstatCampanya } from '../../models/campanya.model';

@Component({
  selector: 'app-llista-campanyes',
  imports: [DatePipe, DecimalPipe],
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
}

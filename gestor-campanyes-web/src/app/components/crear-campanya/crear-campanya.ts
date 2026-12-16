import { Component, inject, output, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { HttpErrorResponse } from '@angular/common/http';
import { CampanyaService } from '../../services/campanya.service';

@Component({
  selector: 'app-crear-campanya',
  imports: [ReactiveFormsModule],
  templateUrl: './crear-campanya.html',
  styleUrl: './crear-campanya.css'
})
export class CrearCampanya {
  private readonly campanyaService = inject(CampanyaService);
  private readonly fb = inject(FormBuilder);

  // Avisa el component pare quan s'ha creat una campanya
  readonly creada = output<void>();

  protected readonly enviant = signal(false);
  protected readonly missatgeError = signal<string | null>(null);

  protected readonly formulari = this.fb.nonNullable.group({
    nom: ['', [Validators.required, Validators.minLength(3)]],
    pressupostTotal: [0, [Validators.required, Validators.min(0.01)]],
    dataInici: ['', Validators.required],
    dataFi: ['', Validators.required]
  });

  protected crear(): void {
    if (this.formulari.invalid) {
      this.formulari.markAllAsTouched();
      return;
    }

    const valors = this.formulari.getRawValue();
    this.enviant.set(true);
    this.missatgeError.set(null);

    this.campanyaService.crear({
      nom: valors.nom.trim(),
      pressupostTotal: valors.pressupostTotal,
      // Converteix l'hora local del navegador a ISO 8601 (UTC)
      dataInici: new Date(valors.dataInici).toISOString(),
      dataFi: new Date(valors.dataFi).toISOString()
    }).subscribe({
      next: () => {
        this.enviant.set(false);
        this.formulari.reset();
        this.creada.emit();
      },
      error: (err: HttpErrorResponse) => {
        this.enviant.set(false);
        this.missatgeError.set(
          err.status === 0
            ? "No s'ha pogut connectar amb l'API."
            : err.error?.detail ?? err.error?.title ?? 'Error inesperat.'
        );
      }
    });
  }
}

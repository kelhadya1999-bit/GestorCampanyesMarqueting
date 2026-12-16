import { Component, inject, signal } from '@angular/core';
import { CampanyaService } from './services/campanya.service';

@Component({
  imports: [],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('gestor-campanyes-web');

  private readonly campanyaService = inject(CampanyaService);

  constructor() {
    // Prova temporal: comprovar que Angular arriba a l'API
    this.campanyaService.llistar().subscribe({
      next: campanyes => console.log('Campanyes:', campanyes),
      error: err => console.error('Error connectant amb l\'API:', err)
    });
  }
}

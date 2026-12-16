import { Component } from '@angular/core';
import { LlistaCampanyes } from './components/llista-campanyes/llista-campanyes';

@Component({
  imports: [LlistaCampanyes],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App { }

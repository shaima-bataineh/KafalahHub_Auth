import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { Preloader } from './Shared/Components/preloader/preloader';

@Component({
  selector: 'app-root',
  imports: [Preloader, RouterOutlet],
  templateUrl: './app.html',
  styleUrl: './app.css',
})
export class App {}

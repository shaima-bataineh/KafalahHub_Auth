import { Component, inject } from '@angular/core';
import { InitialLoad } from '../../../Core/Services/initial-load';

@Component({
  selector: 'app-preloader',
  templateUrl: './preloader.html',
  styleUrl: './preloader.css',
})
export class Preloader {
  protected readonly loading = inject(InitialLoad).loading;
}

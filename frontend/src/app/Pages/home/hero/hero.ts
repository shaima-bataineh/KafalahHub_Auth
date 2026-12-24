import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Reveal } from '../../../Shared/Directive/reveal';

@Component({
  selector: 'app-hero',
  imports: [Reveal, RouterLink],
  templateUrl: './hero.html',
  styleUrl: './hero.css',
})
export class Hero { }

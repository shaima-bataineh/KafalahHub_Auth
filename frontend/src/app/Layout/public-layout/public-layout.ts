import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { Header } from '../header/header';
import { Footer } from '../footer/footer';
import { AiAssistant } from '../../Shared/Components/ai-assistant/ai-assistant';

@Component({
  selector: 'app-public-layout',
  imports: [RouterOutlet, Header, Footer,AiAssistant],
  templateUrl: './public-layout.html',
  styleUrl: './public-layout.css',
  host: { class: 'public-site' },
})
export class PublicLayout {}

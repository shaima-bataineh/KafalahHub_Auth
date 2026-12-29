import { Component, ElementRef, inject, signal, viewChild } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { finalize } from 'rxjs';
import { AiAssistant as AiAssistantService } from '../../../Core/Services/Ai/ai-assistant';
import { ChatMessage } from '../../../Models/ChatMessage';

const WELCOME_MESSAGE: ChatMessage = {
  role: 'model',
  content:
    'Welcome to KafalaHub! 👋\nHow can I help you today? Feel free to ask about child sponsorships, donations, or PDF receipts.',
};

@Component({
  imports: [FormsModule],
  selector: 'app-ai-assistant',
  styleUrl: './ai-assistant.css',
  templateUrl: './ai-assistant.html',
})
export class AiAssistant {
  private readonly aiService = inject(AiAssistantService);
  private readonly messagesBox = viewChild<ElementRef<HTMLDivElement>>('messagesBox');

  protected readonly isOpen = signal(false);
  protected readonly loading = signal(false);
  protected readonly error = signal('');
  protected readonly messages = signal<ChatMessage[]>([WELCOME_MESSAGE]);

  protected readonly quickQuestions = [
    'How can I sponsor a child?',
    'How do I make a one-off donation?',
    'How do I download a PDF receipt?',
  ];

  protected draft = '';

  protected toggle(): void {
    this.isOpen.update((open) => !open);
    if (this.isOpen()) {
      this.scrollToBottom();
    }
  }

  protected clearChat(): void {
    this.messages.set([WELCOME_MESSAGE]);
    this.error.set('');
  }

  protected send(presetText?: string): void {
    const text = (presetText ?? this.draft).trim();
    if (!text || this.loading()) return;

    // Exclude the initial welcome message and send only the last 8 messages as history
    const history = this.messages().slice(1).slice(-8);

    this.error.set('');
    this.messages.update((list) => [...list, { role: 'user', content: text }]);
    if (!presetText) {
      this.draft = '';
    }
    this.loading.set(true);
    this.scrollToBottom();

    this.aiService
      .sendMessage({ message: text, history })
      .pipe(finalize(() => this.loading.set(false)))
      .subscribe({
        next: (res) => {
          this.messages.update((list) => [
            ...list,
            { role: 'model', content: res.reply },
          ]);
          this.scrollToBottom();
        },
        error: (err) => {
          console.error('AI Assistant error:', err);
          if (err?.status === 429) {
            this.error.set('Too many messages sent. Please wait a moment and try again.');
          } else {
            this.error.set('Unable to reach the AI assistant right now. Please try again shortly.');
          }
          this.scrollToBottom();
        },
      });
  }

  private scrollToBottom(): void {
    setTimeout(() => {
      const el = this.messagesBox()?.nativeElement;
      if (el) {
        el.scrollTop = el.scrollHeight;
      }
    }, 0);
  }
}

import { HttpClient } from '@angular/common/http';
import { inject, Service } from '@angular/core';
import { environment } from '../../../../environments/environment';
import { ChatRequest, ChatResponse } from '../../../Models/ChatMessage';

@Service()
export class AiAssistant {

  private http = inject(HttpClient);
  private urlBase = `${environment.apiUrl}/AiAssistant`;

  sendMessage(chatRequest: ChatRequest) {
    return this.http.post<ChatResponse>(`${this.urlBase}/chat`, chatRequest);
  }


}
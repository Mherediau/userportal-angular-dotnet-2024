import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { firstValueFrom } from 'rxjs';
import { environment } from '../../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class ChatbotService {
  private http = inject(HttpClient);
  private apiUrl = `${environment.apiUrl}/chatbot`;

  private conversationHistory: string[] = [];

  async sendMessage(message: string): Promise<string> {
    this.conversationHistory.push(message);

    const response = await firstValueFrom(
      this.http.post<{ response: string }>(
        `${this.apiUrl}/message`,
        {
          message,
          conversationHistory: this.conversationHistory
        }
      )
    );

    this.conversationHistory.push(response.response);
    return response.response;
  }

  clearHistory(): void {
    this.conversationHistory = [];
  }
}

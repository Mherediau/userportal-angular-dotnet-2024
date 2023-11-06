import { Component, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatFormFieldModule } from '@angular/material/form-field';
import { FormsModule } from '@angular/forms';
import { ChatbotService } from '../../../core/services/chatbot.service';

interface ChatMessage {
  content: string;
  isUser: boolean;
  timestamp: Date;
}

@Component({
  selector: 'app-chatbot',
  standalone: true,
  imports: [
    CommonModule,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatInputModule,
    MatFormFieldModule,
    FormsModule
  ],
  templateUrl: './chatbot.component.html',
  styleUrls: ['./chatbot.component.scss']
})
export class ChatbotComponent {
  private chatbotService = inject(ChatbotService);

  messages = signal<ChatMessage[]>([
    {
      content: 'Hello! I am your AI assistant. How can I help you today?',
      isUser: false,
      timestamp: new Date()
    }
  ]);

  userInput = '';
  isLoading = signal(false);

  async sendMessage(): Promise<void> {
    if (!this.userInput.trim() || this.isLoading()) {
      return;
    }

    const userMessage: ChatMessage = {
      content: this.userInput,
      isUser: true,
      timestamp: new Date()
    };

    this.messages.update(msgs => [...msgs, userMessage]);
    const currentInput = this.userInput;
    this.userInput = '';
    this.isLoading.set(true);

    try {
      const response = await this.chatbotService.sendMessage(currentInput);
      
      const botMessage: ChatMessage = {
        content: response,
        isUser: false,
        timestamp: new Date()
      };

      this.messages.update(msgs => [...msgs, botMessage]);
    } catch (error) {
      const errorMessage: ChatMessage = {
        content: 'Sorry, I encountered an error. Please try again.',
        isUser: false,
        timestamp: new Date()
      };

      this.messages.update(msgs => [...msgs, errorMessage]);
    } finally {
      this.isLoading.set(false);
    }
  }

  handleKeyPress(event: KeyboardEvent): void {
    if (event.key === 'Enter' && !event.shiftKey) {
      event.preventDefault();
      this.sendMessage();
    }
  }
}

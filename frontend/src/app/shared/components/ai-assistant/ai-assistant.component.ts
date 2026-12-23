import { Component, ElementRef, effect, inject, signal, viewChild } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { LucideAngularModule, Sparkles, X, Send, Bot } from 'lucide-angular';
import { Product } from '../../../core/models/catalog.model';
import { AiService } from '../../../core/services/ai.service';
import { InrCurrencyPipe } from '../../pipes/inr-currency.pipe';

interface ChatMessage {
  sender: 'user' | 'assistant';
  text: string;
  products?: Product[];
}

@Component({
  selector: 'app-ai-assistant',
  standalone: true,
  imports: [FormsModule, RouterLink, LucideAngularModule, InrCurrencyPipe],
  template: `
    <!-- Floating Trigger -->
    <button
      type="button"
      (click)="toggleOpen()"
      aria-label="Open MORA AI Shopping Assistant"
      class="fixed bottom-5 right-5 z-50 inline-flex items-center gap-2 rounded-full bg-teal-700 px-4 py-3 text-xs font-semibold text-white shadow-lg hover:bg-teal-800 transition-all"
    >
      <lucide-icon [img]="Sparkles" class="h-4 w-4" />
      <span>MORA AI</span>
    </button>

    <!-- Chat Drawer -->
    @if (open()) {
      <div class="fixed bottom-20 right-5 z-50 flex h-[470px] w-[360px] max-w-[calc(100vw-2.5rem)] flex-col overflow-hidden rounded-2xl border border-zinc-200 bg-white shadow-2xl">
        <div class="flex items-center justify-between border-b border-zinc-200 bg-teal-700 px-4 py-3 text-white">
          <div class="flex items-center gap-2">
            <lucide-icon [img]="Bot" class="h-4 w-4" />
            <div>
              <p class="text-xs font-semibold leading-none">MORA AI Assistant</p>
              <p class="mt-0.5 text-[10px] text-teal-100">Ask anything about products, orders &amp; store</p>
            </div>
          </div>
          <button type="button" (click)="open.set(false)" class="rounded p-1 hover:bg-teal-800" aria-label="Close AI Assistant">
            <lucide-icon [img]="X" class="h-4 w-4" />
          </button>
        </div>

        <div #messagesContainer class="flex-1 overflow-y-auto p-3.5 space-y-3 bg-zinc-50/70">
          @for (msg of messages(); track $index) {
            <div [class.text-right]="msg.sender === 'user'">
              <div
                class="inline-block max-w-[85%] rounded-xl px-3 py-2 text-xs leading-relaxed text-left whitespace-pre-line"
                [class.bg-teal-700]="msg.sender === 'user'"
                [class.text-white]="msg.sender === 'user'"
                [class.bg-white]="msg.sender === 'assistant'"
                [class.text-zinc-800]="msg.sender === 'assistant'"
                [class.border]="msg.sender === 'assistant'"
                [class.border-zinc-200]="msg.sender === 'assistant'"
              >
                {{ msg.text }}
              </div>

              @if (msg.products && msg.products.length > 0) {
                <div class="mt-2 space-y-1.5 text-left">
                  @for (p of msg.products; track p.id) {
                    <a
                      [routerLink]="['/products', p.id]"
                      (click)="open.set(false)"
                      class="flex items-center gap-2.5 rounded-lg border border-zinc-200 bg-white p-2 hover:border-teal-600 transition-colors"
                    >
                      <img [src]="p.images[0]" [alt]="p.name" class="h-10 w-10 rounded object-cover bg-zinc-100 shrink-0" />
                      <div class="min-w-0 flex-1">
                        <p class="truncate text-xs font-semibold text-zinc-900">{{ p.name }}</p>
                        <p class="text-[11px] text-zinc-500">{{ p.price | inr }} · {{ p.rating.toFixed(1) }}★</p>
                      </div>
                    </a>
                  }
                </div>
              }
            </div>
          }

          @if (loading()) {
            <div class="flex items-center gap-2">
              <div class="inline-flex items-center gap-2 rounded-xl border border-zinc-200 bg-white px-3 py-2 text-xs text-zinc-600">
                <span class="inline-flex gap-1" aria-hidden="true">
                  <span class="h-1.5 w-1.5 rounded-full bg-teal-600 animate-bounce [animation-delay:-0.2s]"></span>
                  <span class="h-1.5 w-1.5 rounded-full bg-teal-600 animate-bounce [animation-delay:-0.1s]"></span>
                  <span class="h-1.5 w-1.5 rounded-full bg-teal-600 animate-bounce"></span>
                </span>
                <span>Processing your message...</span>
              </div>
            </div>
          }
        </div>

        <!-- Quick Prompts -->
        <div class="flex gap-1.5 overflow-x-auto border-t border-zinc-100 bg-white px-3 py-2">
          @for (chip of quickPrompts; track chip) {
            <button
              type="button"
              (click)="sendPrompt(chip)"
              class="shrink-0 rounded-full border border-zinc-200 bg-zinc-50 px-2.5 py-1 text-[10px] font-medium text-zinc-700 hover:border-teal-600 hover:text-teal-800"
            >
              {{ chip }}
            </button>
          }
        </div>

        <form (ngSubmit)="submit()" class="flex items-center gap-2 border-t border-zinc-200 bg-white p-2.5">
          <input
            type="text"
            [(ngModel)]="input"
            name="aiInput"
            placeholder="Ask anything about MORA or products..."
            class="min-w-0 flex-1 rounded-lg border border-zinc-300 px-3 py-1.5 text-xs focus:border-teal-700 focus:outline-none"
          />
          <button
            type="submit"
            [disabled]="loading() || !input.trim()"
            class="inline-flex h-8 w-8 items-center justify-center rounded-lg bg-teal-700 text-white hover:bg-teal-800 disabled:opacity-40"
            aria-label="Send message"
          >
            <lucide-icon [img]="Send" class="h-3.5 w-3.5" />
          </button>
        </form>
      </div>
    }
  `,
})
export class AiAssistantComponent {
  private readonly ai = inject(AiService);

  readonly messagesContainer = viewChild<ElementRef<HTMLDivElement>>('messagesContainer');
  readonly open = signal(false);
  readonly loading = signal(false);
  readonly messages = signal<ChatMessage[]>([
    {
      sender: 'assistant',
      text: 'Hi! I am MORA AI. Ask me anything — product recommendations, prices, categories, payment methods, order tracking, promo codes, or returns.',
    },
  ]);

  input = '';
  readonly quickPrompts = [
    'What categories do you have?',
    'Best deals & offers',
    'How to track my order?',
    'Payment methods?',
  ];

  readonly Sparkles = Sparkles;
  readonly X = X;
  readonly Send = Send;
  readonly Bot = Bot;

  constructor() {
    effect(() => {
      this.messages();
      this.loading();
      if (this.open()) {
        this.scrollToBottom();
      }
    });
  }

  toggleOpen(): void {
    this.open.update((v) => !v);
    if (this.open()) {
      this.scrollToBottom();
    }
  }

  sendPrompt(text: string): void {
    this.input = text;
    this.submit();
  }

  submit(): void {
    const q = this.input.trim();
    if (!q || this.loading()) return;

    this.messages.update((list) => [...list, { sender: 'user', text: q }]);
    this.input = '';
    this.loading.set(true);
    this.scrollToBottom();

    this.ai.chat(q).subscribe({
      next: (res) => {
        this.messages.update((list) => [
          ...list,
          { sender: 'assistant', text: res.reply, products: res.products },
        ]);
        this.loading.set(false);
        this.scrollToBottom();
      },
      error: () => {
        this.messages.update((list) => [
          ...list,
          { sender: 'assistant', text: 'Sorry, I could not process that right now. Please try again.' },
        ]);
        this.loading.set(false);
        this.scrollToBottom();
      },
    });
  }

  private scrollToBottom(): void {
    setTimeout(() => {
      const el = this.messagesContainer()?.nativeElement;
      if (el) {
        el.scrollTop = el.scrollHeight;
      }
    }, 0);
  }
}

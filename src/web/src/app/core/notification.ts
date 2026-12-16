import { Service, signal } from '@angular/core';

@Service()
export class NotificationService {
  readonly message = signal<string | null>(null);

  error(text: string) {
    this.message.set(text);
  }
  
  clear() {
    this.message.set(null);
  }
}

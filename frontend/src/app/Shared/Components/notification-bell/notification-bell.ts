import { DatePipe, isPlatformBrowser } from '@angular/common';
import {
  Component,
  DestroyRef,
  ElementRef,
  HostListener,
  PLATFORM_ID,
  computed,
  inject,
  signal,
} from '@angular/core';
import { NotificationService } from '../../../Core/Services/Notifications/notification';
import { AppNotification } from '../../../Models/notification';

const REFRESH_INTERVAL_MS = 60_000;
const MAX_ITEMS = 10;

/** Bell with an unread badge and a dropdown of the latest notifications. */
@Component({
  selector: 'app-notification-bell',
  imports: [DatePipe],
  templateUrl: './notification-bell.html',
  styleUrl: './notification-bell.css',
})
export class NotificationBell {
  private readonly service = inject(NotificationService);
  private readonly host = inject<ElementRef<HTMLElement>>(ElementRef);
  private readonly destroyRef = inject(DestroyRef);
  private readonly platformId = inject(PLATFORM_ID);

  protected readonly open = signal(false);
  protected readonly items = signal<AppNotification[]>([]);
  protected readonly unreadCount = signal(0);
  protected readonly loading = signal(false);
  protected readonly loadError = signal(false);
  protected readonly badgeText = computed(() =>
    this.unreadCount() > 99 ? '99+' : String(this.unreadCount()),
  );

  constructor() {
    // Timers and API calls run only in the browser, never during server rendering.
    if (isPlatformBrowser(this.platformId)) {
      this.refreshCount();
      const id = setInterval(() => this.refreshCount(), REFRESH_INTERVAL_MS);
      this.destroyRef.onDestroy(() => clearInterval(id));
    }
  }

  protected toggle() {
    this.open.update((value) => !value);

    if (this.open()) {
      this.loadItems();
    }
  }

  protected loadItems() {
    this.loading.set(true);
    this.loadError.set(false);

    this.service.getAll().subscribe({
      next: (data) => {
        this.items.set(data.slice(0, MAX_ITEMS));
        this.unreadCount.set(data.filter((n) => !n.isRead).length);
        this.loading.set(false);
      },
      error: (err) => {
        console.error('Error loading notifications:', err);
        this.loadError.set(true);
        this.loading.set(false);
      },
    });
  }

  protected markAsRead(notification: AppNotification) {
    if (notification.isRead) return;

    this.service.markAsRead(notification.id).subscribe({
      next: () => {
        this.items.update((list) =>
          list.map((n) => (n.id === notification.id ? { ...n, isRead: true } : n)),
        );
        this.unreadCount.update((count) => Math.max(0, count - 1));
      },
      error: (err) => console.error('Error marking notification as read:', err),
    });
  }

  protected markAllAsRead() {
    this.service.markAllAsRead().subscribe({
      next: () => {
        this.items.update((list) => list.map((n) => ({ ...n, isRead: true })));
        this.unreadCount.set(0);
      },
      error: (err) => console.error('Error marking all notifications as read:', err),
    });
  }

  @HostListener('document:click', ['$event'])
  protected closeOnOutsideClick(event: Event) {
    if (this.open() && !this.host.nativeElement.contains(event.target as Node)) {
      this.open.set(false);
    }
  }

  @HostListener('document:keydown.escape')
  protected closeOnEscape() {
    this.open.set(false);
  }

  // A failed refresh is ignored: the next one retries.
  private refreshCount() {
    this.service.getUnreadCount().subscribe({
      next: (result) => this.unreadCount.set(result.unreadCount),
      error: () => {},
    });
  }
}
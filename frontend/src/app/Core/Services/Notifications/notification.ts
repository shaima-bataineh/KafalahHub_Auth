import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { environment } from '../../../../environments/environment';
import { AppNotification, UnreadCount } from '../../../Models/notification';

@Injectable({ providedIn: 'root' })
export class NotificationService {
  private readonly http = inject(HttpClient);
  private readonly url = `${environment.apiUrl}/Notifications`;

  getAll() {
    return this.http.get<AppNotification[]>(this.url);
  }

  getUnreadCount() {
    return this.http.get<UnreadCount>(`${this.url}/unread-count`);
  }

  markAsRead(id: number) {
    return this.http.put(`${this.url}/${id}/read`, {});
  }

  markAllAsRead() {
    return this.http.put(`${this.url}/read-all`, {});
  }
}
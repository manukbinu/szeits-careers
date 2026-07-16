import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { Notification } from './notification.model';

const BASE_URL = '/api/v1/notifications';

@Injectable({ providedIn: 'root' })
export class NotificationsService {
  private readonly http = inject(HttpClient);

  getMine(): Observable<Notification[]> {
    return this.http.get<Notification[]>(BASE_URL);
  }

  getUnreadCount(): Observable<number> {
    return this.http.get<number>(`${BASE_URL}/unread-count`);
  }

  markAsRead(id: number): Observable<void> {
    return this.http.put<void>(`${BASE_URL}/${id}/read`, {});
  }

  markAllAsRead(): Observable<void> {
    return this.http.put<void>(`${BASE_URL}/read-all`, {});
  }
}

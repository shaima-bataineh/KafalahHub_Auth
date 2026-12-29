import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { environment } from '../../../../environments/environment';
import { NotificationService } from './notification';

describe('NotificationService', () => {
  const url = `${environment.apiUrl}/Notifications`;
  let service: NotificationService;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    service = TestBed.inject(NotificationService);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('gets the notifications', () => {
    service.getAll().subscribe();

    const req = http.expectOne(url);
    expect(req.request.method).toBe('GET');
    req.flush([]);
  });

  it('gets the unread count', () => {
    let count = -1;
    service.getUnreadCount().subscribe((result) => (count = result.unreadCount));

    const req = http.expectOne(`${url}/unread-count`);
    expect(req.request.method).toBe('GET');
    req.flush({ unreadCount: 3 });

    expect(count).toBe(3);
  });

  it('marks one notification as read', () => {
    service.markAsRead(5).subscribe();

    const req = http.expectOne(`${url}/5/read`);
    expect(req.request.method).toBe('PUT');
    req.flush({});
  });

  it('marks all notifications as read', () => {
    service.markAllAsRead().subscribe();

    const req = http.expectOne(`${url}/read-all`);
    expect(req.request.method).toBe('PUT');
    req.flush({});
  });
});
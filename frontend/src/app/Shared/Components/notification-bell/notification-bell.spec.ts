import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { environment } from '../../../../environments/environment';
import { AppNotification } from '../../../Models/notification';
import { NotificationBell } from './notification-bell';

describe('NotificationBell', () => {
  const url = `${environment.apiUrl}/Notifications`;
  const notifications: AppNotification[] = [
    {
      id: 1,
      title: 'Payment Due',
      message: 'Your sponsorship payment is due.',
      link: null,
      isRead: false,
      createdAt: '2026-12-20T10:00:00Z',
    },
    {
      id: 2,
      title: 'Sponsorship Approved',
      message: 'Your request was approved.',
      link: null,
      isRead: true,
      createdAt: '2026-12-19T09:00:00Z',
    },
  ];
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  function create(unreadCount: number) {
    const view = TestBed.createComponent(NotificationBell);
    http.expectOne(`${url}/unread-count`).flush({ unreadCount });
    view.detectChanges();
    return view;
  }

  function open(view: ReturnType<typeof create>, data: AppNotification[]) {
    view.nativeElement.querySelector('.bell-btn').click();
    http.expectOne(url).flush(data);
    view.detectChanges();
  }

  it('hides the badge when nothing is unread', () => {
    const view = create(0);

    expect(view.nativeElement.querySelector('.bell-badge')).toBeNull();
  });

  it('shows the unread count in the badge', () => {
    const view = create(3);

    expect(view.nativeElement.querySelector('.bell-badge').textContent.trim()).toBe('3');
  });

  it('lists the notifications and marks the unread ones', () => {
    const view = create(1);
    open(view, notifications);

    const items = view.nativeElement.querySelectorAll('.bell-item');
    expect(items.length).toBe(2);
    expect(items[0].classList).toContain('unread');
    expect(items[1].classList).not.toContain('unread');
  });

  it('shows an empty state', () => {
    const view = create(0);
    open(view, []);

    expect(view.nativeElement.querySelector('.bell-state').textContent).toContain(
      'No notifications yet.',
    );
  });

  it('marks one notification as read and updates the badge', () => {
    const view = create(1);
    open(view, notifications);

    view.nativeElement.querySelector('.bell-item').click();
    const req = http.expectOne(`${url}/1/read`);
    expect(req.request.method).toBe('PUT');
    req.flush({});
    view.detectChanges();

    expect(view.nativeElement.querySelector('.bell-badge')).toBeNull();
    expect(view.nativeElement.querySelector('.bell-item').classList).not.toContain('unread');
  });

  it('marks all notifications as read', () => {
    const view = create(2);
    open(
      view,
      notifications.map((n) => ({ ...n, isRead: false })),
    );

    view.nativeElement.querySelector('.bell-head .bell-link').click();
    http.expectOne(`${url}/read-all`).flush({});
    view.detectChanges();

    expect(view.nativeElement.querySelector('.bell-badge')).toBeNull();
    expect(view.nativeElement.querySelectorAll('.bell-item.unread').length).toBe(0);
  });
});
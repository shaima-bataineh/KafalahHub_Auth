import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { environment } from '../../../../environments/environment';
import { Users } from './users';

const api = environment.apiUrl;

const ADMIN = {
  id: 1,
  fullName: 'Admin One',
  email: 'admin@kafalahub.org',
  phoneNumber: '+962790000001',
  role: 'Admin',
  isActive: true,
  createdAt: '2026-12-01T00:00:00Z',
};
const OFFICER = {
  id: 2,
  fullName: 'Lina Officer',
  email: 'lina.officer@kafalahub.org',
  phoneNumber: '+962790000002',
  role: 'CaseOfficer',
  isActive: true,
  createdAt: '2026-12-02T00:00:00Z',
};
const ROLES = [
  { id: 1, name: 'Admin' },
  { id: 2, name: 'CaseOfficer' },
  { id: 3, name: 'Sponsor' },
];

const pageOf = (items: unknown[]) => ({
  items,
  pageNumber: 1,
  pageSize: 10,
  totalCount: items.length,
  totalPages: 1,
  hasPreviousPage: false,
  hasNextPage: false,
});

describe('Users', () => {
  let fixture: ComponentFixture<Users>;
  let http: HttpTestingController;

  const page = () => fixture.nativeElement as HTMLElement;
  const listRequest = () =>
    http.expectOne((request) => request.method === 'GET' && request.url === `${api}/users`);

  function type(selector: string, value: string): void {
    const input = page().querySelector<HTMLInputElement>(selector)!;
    input.value = value;
    input.dispatchEvent(new Event('input'));
  }

  function buttonWithText(text: string, within: ParentNode = page()): HTMLElement | undefined {
    return Array.from(within.querySelectorAll<HTMLElement>('button')).find((button) =>
      button.textContent?.trim().includes(text),
    );
  }

  function fillAddForm(email: string): void {
    type('#newName', 'Sara Officer');
    type('#newEmail', email);
    type('#newPhone', '0791234567');
    type('#newPassword', 'Kafala@123');
    page().querySelector('#newName')!.closest('form')!.dispatchEvent(new Event('submit'));
  }

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Users],
      providers: [provideHttpClient(), provideHttpClientTesting()],
    }).compileComponents();

    http = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(Users);
    fixture.detectChanges();

    listRequest().flush(pageOf([ADMIN, OFFICER]));
    http.expectOne(`${api}/roles`).flush(ROLES);
    await fixture.whenStable();
  });

  afterEach(() => http.verify());

  it('lists the users with their roles', () => {
    const rows = page().querySelectorAll('tbody tr');
    expect(rows.length).toBe(2);
    expect(rows[1].textContent).toContain('lina.officer@kafalahub.org');
    expect(rows[1].textContent).toContain('Case officer');
  });

  it('creates a case officer and reloads the list', async () => {
    buttonWithText('Add user')!.click();
    await fixture.whenStable();

    fillAddForm('sara@kafalahub.org');

    const create = http.expectOne(`${api}/users`);
    expect(create.request.method).toBe('POST');
    expect(create.request.body).toEqual({
      fullName: 'Sara Officer',
      email: 'sara@kafalahub.org',
      phoneNumber: '0791234567',
      password: 'Kafala@123',
      role: 'CaseOfficer',
    });
    create.flush({ ...OFFICER, id: 3, fullName: 'Sara Officer', email: 'sara@kafalahub.org' });
    fixture.detectChanges();

    listRequest().flush(pageOf([ADMIN, OFFICER]));
    await fixture.whenStable();
    expect(page().textContent).toContain('Account created for sara@kafalahub.org');
  });

  it('shows a message when the email is already used', async () => {
    buttonWithText('Add user')!.click();
    await fixture.whenStable();

    fillAddForm('lina.officer@kafalahub.org');

    http
      .expectOne(`${api}/users`)
      .flush({ title: 'Conflict' }, { status: 409, statusText: 'Conflict' });
    await fixture.whenStable();

    expect(page().textContent).toContain('An account with this email already exists.');
  });

  it('asks before deactivating a user', async () => {
    buttonWithText('Deactivate', page().querySelectorAll('tbody tr')[1])!.click();
    await fixture.whenStable();

    http.expectNone(`${api}/users/2/status`);
    buttonWithText('Yes, deactivate', page().querySelectorAll('tbody tr')[1])!.click();

    const request = http.expectOne(`${api}/users/2/status`);
    expect(request.request.method).toBe('PUT');
    expect(request.request.body).toEqual({ isActive: false });
    request.flush({ ...OFFICER, isActive: false });
    fixture.detectChanges();

    listRequest().flush(pageOf([ADMIN, { ...OFFICER, isActive: false }]));
    await fixture.whenStable();
  });
});
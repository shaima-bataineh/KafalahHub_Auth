import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { environment } from '../../../../environments/environment';
import { MyProfile } from './my-profile';

const PROFILE = {
  id: 1,
  fullName: 'Omar Al-Quraan',
  email: 'sponsor1@kafalahub.org',
  phoneNumber: '+962791111101',
  role: 'Sponsor',
  createdAt: '2026-12-01T00:00:00Z',
};

describe('MyProfile', () => {
  const url = `${environment.apiUrl}/users/me`;
  let fixture: ComponentFixture<MyProfile>;
  let http: HttpTestingController;

  const page = () => fixture.nativeElement as HTMLElement;

  function type(selector: string, value: string): void {
    const input = page().querySelector<HTMLInputElement>(selector)!;
    input.value = value;
    input.dispatchEvent(new Event('input'));
  }

  function submit(formIndex: number): void {
    page().querySelectorAll('form')[formIndex].dispatchEvent(new Event('submit'));
  }

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [MyProfile],
      providers: [provideHttpClient(), provideHttpClientTesting()],
    }).compileComponents();

    http = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(MyProfile);
    http.expectOne(url).flush(PROFILE);
    await fixture.whenStable();
  });

  afterEach(() => http.verify());

  it('shows the loaded profile with initials and role', () => {
    expect(page().querySelector('.avatar')?.textContent).toContain('OA');
    expect(page().querySelector('.role')?.textContent).toContain('Sponsor');
    expect(page().querySelector<HTMLInputElement>('#email')?.value).toBe(PROFILE.email);
    expect(page().querySelector<HTMLInputElement>('#fullName')?.value).toBe(PROFILE.fullName);
  });

  it('sends the edited name and phone', async () => {
    type('#fullName', 'Omar Quraan');
    type('#phoneNumber', '+962791111101');
    submit(0);

    const request = http.expectOne(url);
    expect(request.request.method).toBe('PUT');
    expect(request.request.body).toEqual({ fullName: 'Omar Quraan', phoneNumber: '+962791111101' });
    request.flush({ ...PROFILE, fullName: 'Omar Quraan' });
    await fixture.whenStable();

    expect(page().textContent).toContain('Your profile was updated.');
  });

  it('does not change the password while the two new passwords differ', async () => {
    type('#currentPassword', 'Kafala@123');
    type('#newPassword', 'Newpass@123');
    type('#confirmPassword', 'Different@123');
    submit(1);
    await fixture.whenStable();

    http.expectNone(`${url}/password`);
    expect(page().textContent).toContain('do not match');
  });

  it('sends the current and new password', async () => {
    type('#currentPassword', 'Kafala@123');
    type('#newPassword', 'Newpass@123');
    type('#confirmPassword', 'Newpass@123');
    submit(1);

    const request = http.expectOne(`${url}/password`);
    expect(request.request.method).toBe('PUT');
    expect(request.request.body).toEqual({ currentPassword: 'Kafala@123', newPassword: 'Newpass@123' });
    request.flush(null);
    await fixture.whenStable();

    expect(page().textContent).toContain('Your password was changed.');
  });
});
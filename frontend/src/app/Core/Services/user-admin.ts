import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { PagedResult } from '../../Models/paged';
import { CreateUserRequest, RoleOption, UserListItem, UserQuery } from '../../Models/user';

@Injectable({ providedIn: 'root' })
export class UserAdmin {
  private readonly http = inject(HttpClient);
  private readonly url = `${environment.apiUrl}/users`;

  search(query: UserQuery): Observable<PagedResult<UserListItem>> {
    let params = new HttpParams().set('page', query.page).set('pageSize', query.pageSize);
    if (query.search) params = params.set('search', query.search);
    if (query.roleId !== undefined) params = params.set('roleId', query.roleId);
    if (query.isActive !== undefined) params = params.set('isActive', query.isActive);
    return this.http.get<PagedResult<UserListItem>>(this.url, { params });
  }

  create(request: CreateUserRequest): Observable<UserListItem> {
    return this.http.post<UserListItem>(this.url, request);
  }

  assignRole(id: number, role: string): Observable<UserListItem> {
    return this.http.put<UserListItem>(`${this.url}/${id}/role`, { role });
  }

  setActive(id: number, isActive: boolean): Observable<UserListItem> {
    return this.http.put<UserListItem>(`${this.url}/${id}/status`, { isActive });
  }

  roles(): Observable<RoleOption[]> {
    return this.http.get<RoleOption[]>(`${environment.apiUrl}/roles`);
  }
}
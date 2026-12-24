import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';
import { NeedCategory,CreateNeedCategoryRequest,UpdateNeedCategoryRequest } from '../../Models/need-category';

@Injectable({
  providedIn: 'root',
})
export class NeedCategoryService {
    private readonly http = inject(HttpClient);
    private readonly baseUrl = `${environment.apiUrl}/NeedCategories`;

    constructor()
    {
        console.log('need category service instance created !');  
    }

    getAll()
    {
        return this.http.get<NeedCategory[]>(this.baseUrl);
    }

    //2.
    getById(id:number){
        return this.http.get<NeedCategory>(`${this.baseUrl}/${id}`);
    }

    //3
    create(request:CreateNeedCategoryRequest){
        return this.http.post<NeedCategory>(this.baseUrl,request);
    }

    //4
    update(id:number,request:UpdateNeedCategoryRequest){
        return this.http.put<void>(`${this.baseUrl}/${id}`,request);
    }
    //5
    delete(id:number){
        return this.http.delete<void>(`${this.baseUrl}/${id}`);
    }

    setImage(id: number, file: File) {
        const body = new FormData();
        body.append('image', file);
        return this.http.put<NeedCategory>(`${this.baseUrl}/${id}/image`, body);
    }

    removeImage(id: number) {
        return this.http.delete<NeedCategory>(`${this.baseUrl}/${id}/image`);
    }
}

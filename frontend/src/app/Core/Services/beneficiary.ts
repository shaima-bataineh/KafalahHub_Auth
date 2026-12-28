import { HttpClient,HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Beneficiary, CreateBeneficiaryRequest, CreateBeneficiaryResponse,UpdateBeneficiaryStatusRequest,PublicChild , PublicBeneficiaryDetails,BeneficiaryStaffDetails,BeneficiaryHistory,UpdateBeneficiaryRequest } from '../../Models/beneficiary';
import { BeneficiaryStatus } from '../../Models/beneficiary-enums';
import { PagedResult } from '../../Models/paged';

@Injectable({providedIn: 'root'}) // manage create service + provide to app
export class BeneficiaryService {
    private readonly http = inject(HttpClient);// send requests to backend

    private readonly beneficiaryUrl = `${environment.apiUrl}/Beneficiaries`;

    getPublicBeneficiaries(
  pageNumber: number,
  pageSize: number,
  city?: string
): Observable<PagedResult<PublicChild>> {
 const params: Record<string, string | number> = {
  pageNumber,
  pageSize,
};

if (city) {
  params['city'] = city;
}

  return this.http.get<PagedResult<PublicChild>>(
    `${this.beneficiaryUrl}/public`,
    { params }
  );
}
    getAll(status?: BeneficiaryStatus): Observable<Beneficiary[]> {
  let params = new HttpParams();

  if (status !== undefined) {
    params = params.set('status', status);
  }

  return this.http.get<Beneficiary[]>(
    this.beneficiaryUrl,
    { params }
  );
}

getDetails(id: number): Observable<PublicBeneficiaryDetails | BeneficiaryStaffDetails> {
  return this.http.get<PublicBeneficiaryDetails | BeneficiaryStaffDetails>(
    `${this.beneficiaryUrl}/${id}/details`
  );
}

getById(id: number): Observable<CreateBeneficiaryResponse> {
  return this.http.get<CreateBeneficiaryResponse>(
    `${this.beneficiaryUrl}/${id}`
  );
}

// create beneficiary
create(
  request: CreateBeneficiaryRequest,
  photo?: File
): Observable<CreateBeneficiaryResponse> {

  const formData = new FormData();


  formData.append('FullName', request.fullName);
  formData.append('FirstName', request.firstName);
  formData.append('DateOfBirth', request.dateOfBirth);
  formData.append('Gender', request.gender.toString());
  formData.append('City', request.city);
  formData.append('GuardianName', request.guardianName);
  formData.append('GuardianPhone', request.guardianPhone);
  formData.append('SchoolGrade', request.schoolGrade);
  formData.append('Story', request.story);
  formData.append('MonthlyNeed', request.monthlyNeed.toString());

  request.needCategoryIds.forEach(id => {
    formData.append('NeedCategoryIds', id.toString());
  });

  if (photo) {
    formData.append('Photo', photo);
  }

  return this.http.post<CreateBeneficiaryResponse>(
    this.beneficiaryUrl,
    formData
  );
}

//update patch
// Update beneficiary
update(
  id: number,
  request: UpdateBeneficiaryRequest,
  photo?: File
): Observable<void> {

  const formData = new FormData();

  if (request.fullName !== undefined)
    formData.append('FullName', request.fullName);

  if (request.firstName !== undefined)
    formData.append('FirstName', request.firstName);

  if (request.dateOfBirth !== undefined)
    formData.append('DateOfBirth', request.dateOfBirth);

  if (request.gender !== undefined)
    formData.append('Gender', request.gender.toString());

  if (request.city !== undefined)
    formData.append('City', request.city);

  if (request.guardianName !== undefined)
    formData.append('GuardianName', request.guardianName);

  if (request.guardianPhone !== undefined)
    formData.append('GuardianPhone', request.guardianPhone);

  if (request.schoolGrade !== undefined)
    formData.append('SchoolGrade', request.schoolGrade);

  if (request.story !== undefined)
    formData.append('Story', request.story);

  if (request.monthlyNeed !== undefined)
    formData.append('MonthlyNeed', request.monthlyNeed.toString());

  request.needCategoryIds?.forEach(id => {
    formData.append('NeedCategoryIds', id.toString());
  });

  if (photo) {
    formData.append('Photo', photo);
  }

  return this.http.patch<void>(
    `${this.beneficiaryUrl}/${id}`,
    formData
  );
}

//Update Status beneficiary
updateStatus(
 id:number, 
 request: UpdateBeneficiaryStatusRequest
):Observable<void>{
    return this.http.put<void>(
        `${this.beneficiaryUrl}/${id}/status`, 
        request
    );
};
//history beneficiary
getHistory(id: number): Observable<BeneficiaryHistory> {
  return this.http.get<BeneficiaryHistory>(
    `${this.beneficiaryUrl}/${id}/history`
  );
}
}

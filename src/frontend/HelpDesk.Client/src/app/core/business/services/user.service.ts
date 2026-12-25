import { CreateUserAccountRequest } from "@/features/users/create/create-user-account-request";
import { CreateUserAccountResponse } from "@/features/users/create/create-user-account-response";
import { ApiResponseWithData } from "@/core/business/model/api-response";
import { HttpClient } from "@angular/common/http";
import { Injectable, inject } from "@angular/core";
import { Observable } from "rxjs";
import { environment } from "../../../../environments/environment";
import { GetAllUsersResponse } from "@/features/users/get-all/get-all-users-response";
import { QueryParameters } from "../pagination/query-parameters";
import { GetByIdUserQuery } from "@/features/users/get-by-id/get-by-id-user-query";
import { GetByIdUserResponse } from "@/features/users/get-by-id/get-by-id-user-response";
import { GetMyAccountResponse } from "@/features/users/get-my/get-my-account-response";

@Injectable({
  providedIn: 'root',
})
export class UserService {
  private readonly http = inject(HttpClient);

  getAllUsers(
    queryParameters: QueryParameters,
  ): Observable<ApiResponseWithData<GetAllUsersResponse>> {
    return this.http.get<ApiResponseWithData<GetAllUsersResponse>>(
      `${environment.apiUrl}/users`,
      {
        params: {
          ...queryParameters,
        },
      },
    )
  }

  getCurrentUser(): Observable<ApiResponseWithData<GetMyAccountResponse>> {
    return this.http.get<ApiResponseWithData<GetMyAccountResponse>>(
      `${environment.apiUrl}/users/me`,
    );
  }

  getByIdUser(query: GetByIdUserQuery)
    : Observable<ApiResponseWithData<GetByIdUserResponse>> {
    return this.http.get<ApiResponseWithData<GetByIdUserResponse>>(
      `${environment.apiUrl}/admin/users/${query.userId}`,
    );
  }

  createUserAccount(request: CreateUserAccountRequest)
    : Observable<ApiResponseWithData<CreateUserAccountResponse>> {
    return this.http.post<ApiResponseWithData<CreateUserAccountResponse>>(
      `${environment.apiUrl}/admin/users`,
      request,
    );
  }
}

import { CreateTicketRequest } from "@/features/tickets/create/create-ticket-request";
import { CreateTicketResponse } from "@/features/tickets/create/create-ticket-response";
import { ApiResponseWithData } from "@/core/business/model/api-response";
import { inject, Injectable } from "@angular/core";
import { Observable } from "rxjs";
import { environment } from "../../../../environments/environment";
import { HttpClient } from "@angular/common/http";
import { AssignTicketResponse } from "@/features/tickets/assign/assign-ticket.response";
import { AssignTicketRequest } from "@/features/tickets/assign/assign-ticket.request";
import { DeleteTicketRequest } from "@/features/tickets/delete/delete-ticket-request";
import { QueryParameters } from "../pagination/query-parameters";
import { GetAllTicketsResponse } from "@/features/tickets/get-all/get-all-tickets-response";
import { GetByIdTicketQuery } from "@/features/tickets/get-by-id/get-by-id-ticket.query";
import { GetByIdTicketResponse } from "@/features/tickets/get-by-id/get-by-id-ticket.response";

@Injectable({
  providedIn: 'root',
})
export class TicketService {
  private readonly http = inject(HttpClient);

  AssignTicket(request: AssignTicketRequest)
    : Observable<ApiResponseWithData<AssignTicketResponse>> {
    return this.http
      .post<ApiResponseWithData<AssignTicketResponse>>(
        `${environment.apiUrl}/admin/tickets/assign`,
        request,
      );
  }

  getAllTickets(
    queryParameters: QueryParameters,
  )
    : Observable<ApiResponseWithData<GetAllTicketsResponse>> {
    return this.http.get<ApiResponseWithData<GetAllTicketsResponse>>(
      `${environment.apiUrl}/admin/tickets`,
      {
        params: {
          ...queryParameters,
        },
      },
    );
  }

  getByIdTicket(query: GetByIdTicketQuery)
    : Observable<ApiResponseWithData<GetByIdTicketResponse>> {
    return this.http.post<ApiResponseWithData<GetByIdTicketResponse>>(
      `${environment.apiUrl}admin/tickets/${query.ticketId}`,
      query,
    );
  }

  createTicket(request: CreateTicketRequest)
    : Observable<ApiResponseWithData<CreateTicketResponse>> {
    const body = new FormData();
    body.append("TicketTitle", request.ticketTitle);
    body.append("TicketSubject", request.ticketSubject);
    body.append("CommentContent", request.commentContent);
    for (const file of request.attachments) {
      body.append("Attachments", file, file.name);
    }

    return this.http.post<ApiResponseWithData<CreateTicketResponse>>(
      `${environment.apiUrl}/me/tickets`,
      body,
    );
  }

  deleteTicket(request: DeleteTicketRequest): Observable<void> {
    return this.http.delete<void>(
      `${environment.apiUrl}/admin/tickets`,
      {
        body: {
          ticketRowVersion: request.ticketRowVersion,
        },
      },
    );
  }
}

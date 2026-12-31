export interface CreateTicketRequest {
  ticketTitle: string;
  ticketSubject: string;
  commentContent: string;
  attachments: File[];
}

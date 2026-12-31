import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideTranslateService } from '@ngx-translate/core';
import { of, Subject, throwError } from 'rxjs';
import { TicketService } from '@/core/business/services/ticket.service';
import { environment } from '../../../../environments/environment';
import { CreateTicketComponent } from './create-ticket';

describe('CreateTicketComponent', () => {
  let fixture: ComponentFixture<CreateTicketComponent>;
  let component: CreateTicketComponent;
  let createTicket: ReturnType<typeof vi.fn>;

  const response = { time: '2024-06-01T12:00:00Z', message: 'Created', data: { ticketId: 'ticket-id' } };

  beforeEach(async () => {
    createTicket = vi.fn().mockReturnValue(of(response));
    await TestBed.configureTestingModule({
      imports: [CreateTicketComponent],
      providers: [
        { provide: TicketService, useValue: { createTicket } },
        provideTranslateService(),
      ],
    }).compileComponents();

    fixture = TestBed.createComponent(CreateTicketComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  function fillForm(): void {
    component.createTicketForm.patchValue({
      ticketTitle: 'Printer issue',
      ticketSubject: 'Office printer',
      commentContent: 'The printer is offline.',
    });
  }

  function selectFiles(files: File[]): void {
    const input: HTMLInputElement = fixture.nativeElement.querySelector('#attachments');
    Object.defineProperty(input, 'files', { configurable: true, value: files });
    input.dispatchEvent(new Event('change'));
  }

  it('initializes the four fields and requires the three text fields', () => {
    expect(component.createTicketForm.getRawValue()).toEqual({
      ticketTitle: '', ticketSubject: '', commentContent: '', attachments: [],
    });
    component.onCreate();
    expect(component.createTicketForm.invalid).toBe(true);
    expect(component.createTicketForm.controls.ticketTitle.touched).toBe(true);
    expect(component.createTicketForm.controls.ticketSubject.touched).toBe(true);
    expect(component.createTicketForm.controls.commentContent.touched).toBe(true);
    expect(createTicket).not.toHaveBeenCalled();
  });

  it('enforces the backend text length limits', () => {
    fillForm();
    component.createTicketForm.controls.ticketTitle.setValue('a'.repeat(201));
    component.createTicketForm.controls.ticketSubject.setValue('a'.repeat(1001));
    component.createTicketForm.controls.commentContent.setValue('a'.repeat(4001));
    for (const control of [
      component.createTicketForm.controls.ticketTitle,
      component.createTicketForm.controls.ticketSubject,
      component.createTicketForm.controls.commentContent,
    ]) {
      expect(control.hasError('maxlength')).toBe(true);
    }
  });

  it('opens the multiple-file picker from a labelled keyboard-accessible button', () => {
    const input: HTMLInputElement = fixture.nativeElement.querySelector('#attachments');
    const button: HTMLButtonElement = fixture.nativeElement.querySelector('[aria-labelledby="attachments-label choose-attachments-label"]');
    const openPicker = vi.spyOn(input, 'click').mockImplementation(() => undefined);
    expect(input.multiple).toBe(true);
    expect(input.hidden).toBe(true);
    expect(button.type).toBe('button');
    expect(fixture.nativeElement.querySelector('#attachments-label')).toBeTruthy();
    expect(button.querySelector('#choose-attachments-label')).toBeTruthy();
    button.click();
    expect(openPicker).toHaveBeenCalledOnce();
  });

  it('appends subsequent selections and removes only the selected attachment', () => {
    const first = new File(['first'], 'first.txt');
    const second = new File(['second'], 'second.txt');
    const third = new File(['third'], 'third.txt');
    selectFiles([first, second]);
    selectFiles([third]);
    fixture.detectChanges();
    expect(component.createTicketForm.controls.attachments.value).toEqual([first, second, third]);
    const remove: HTMLButtonElement = fixture.nativeElement.querySelectorAll('.attachment-list button')[1];
    remove.click();
    fixture.detectChanges();
    expect(component.createTicketForm.controls.attachments.value).toEqual([first, third]);
    expect(fixture.nativeElement.querySelectorAll('.attachment-list li')).toHaveLength(2);
  });

  it('selects multiple attachments and removes only the chosen file', () => {
    const first = new File(['first'], 'first.txt');
    const second = new File(['second'], 'second.txt');
    selectFiles([first, second]);
    expect(component.createTicketForm.controls.attachments.value).toEqual([first, second]);
    component.removeAttachment(0);
    expect(component.createTicketForm.controls.attachments.value).toEqual([second]);
  });

  it('submits the form and clears it after success', () => {
    fillForm();
    const file = new File(['log'], 'log.txt');
    selectFiles([file]);
    component.onCreate();
    expect(createTicket).toHaveBeenCalledWith({
      ticketTitle: 'Printer issue',
      ticketSubject: 'Office printer',
      commentContent: 'The printer is offline.',
      attachments: [file],
    });
    expect(component.submissionState()).toBe('success');
    expect(component.createTicketForm.getRawValue()).toEqual({
      ticketTitle: '', ticketSubject: '', commentContent: '', attachments: [],
    });
    expect(component.submitting()).toBe(false);
  });

  it('preserves input and reports a failed submission', () => {
    createTicket.mockReturnValue(throwError(() => new Error('Request failed')));
    fillForm();
    component.onCreate();
    expect(component.submissionState()).toBe('error');
    expect(component.createTicketForm.controls.ticketTitle.value).toBe('Printer issue');
    expect(component.submitting()).toBe(false);
  });

  it('does not submit twice while a request is pending', () => {
    const pending = new Subject<typeof response>();
    createTicket.mockReturnValue(pending);
    fillForm();
    component.onCreate();
    component.onCreate();
    expect(component.submitting()).toBe(true);
    expect(createTicket).toHaveBeenCalledTimes(1);
    pending.complete();
    expect(component.submitting()).toBe(false);
  });

  it('reports a response without a ticket ID as a failure', () => {
    createTicket.mockReturnValue(of({ ...response, data: {} }));
    fillForm();
    component.onCreate();
    expect(component.submissionState()).toBe('error');
    expect(component.createTicketForm.controls.ticketTitle.value).toBe('Printer issue');
  });
});

describe('TicketService create request', () => {
  let service: TicketService;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [CreateTicketComponent],
      providers: [provideHttpClient(), provideHttpClientTesting(), provideTranslateService()],
    });
    service = TestBed.inject(TicketService);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('submits only the files remaining after selection and removal', () => {
    const fixture = TestBed.createComponent(CreateTicketComponent);
    fixture.detectChanges();
    const component = fixture.componentInstance;
    component.createTicketForm.patchValue({
      ticketTitle: 'Title', ticketSubject: 'Subject', commentContent: 'Comment',
    });
    const input: HTMLInputElement = fixture.nativeElement.querySelector('#attachments');
    const first = new File(['first'], 'first.txt');
    const removed = new File(['removed'], 'removed.txt');
    const last = new File(['last'], 'last.txt');
    Object.defineProperty(input, 'files', { configurable: true, value: [first, removed] });
    input.dispatchEvent(new Event('change'));
    Object.defineProperty(input, 'files', { configurable: true, value: [last] });
    input.dispatchEvent(new Event('change'));
    component.removeAttachment(1);
    component.onCreate();

    const request = http.expectOne(environment.apiUrl + '/me/tickets');
    const body: unknown = request.request.body;
    if (!(body instanceof FormData)) throw new Error('Expected multipart form data');
    expect(body.getAll('Attachments')).toEqual([first, last]);
    expect(request.request.headers.has('Content-Type')).toBe(false);
    request.flush({ time: '', message: '', data: { ticketId: 'ticket-id' } });
    expect(component.submissionState()).toBe('success');
  });

  it('posts the fields and repeated attachments as multipart form data', () => {
    const first = new File(['one'], 'one.txt');
    const second = new File(['two'], 'two.txt');
    service.createTicket({
      ticketTitle: 'Title',
      ticketSubject: 'Subject',
      commentContent: 'Comment',
      attachments: [first, second],
    }).subscribe();

    const request = http.expectOne(environment.apiUrl + '/me/tickets');
    expect(request.request.method).toBe('POST');
    expect(request.request.headers.has('Content-Type')).toBe(false);
    const body: unknown = request.request.body;
    expect(body).toBeInstanceOf(FormData);
    if (!(body instanceof FormData)) throw new Error('Expected multipart form data');
    expect(body.get('TicketTitle')).toBe('Title');
    expect(body.get('TicketSubject')).toBe('Subject');
    expect(body.get('CommentContent')).toBe('Comment');
    expect(body.getAll('Attachments')).toEqual([first, second]);
    request.flush({ time: '', message: '', data: { ticketId: 'ticket-id' } });
  });
});

import { TicketService } from '@/core/business/services/ticket.service';
import { Component, DestroyRef, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { TranslatePipe } from '@ngx-translate/core';
import { ButtonModule } from 'primeng/button';
import { CardModule } from 'primeng/card';
import { InputTextModule } from 'primeng/inputtext';
import { TextareaModule } from 'primeng/textarea';
import { finalize } from 'rxjs';

@Component({
  selector: 'app-create-ticket',
  imports: [
    CardModule,
    InputTextModule,
    TextareaModule,
    ReactiveFormsModule,
    ButtonModule,
    TranslatePipe,
  ],
  templateUrl: './create-ticket.html',
  styleUrl: './create-ticket.css',
})
export class CreateTicketComponent {
  private readonly fb = inject(FormBuilder);
  private readonly ticketService = inject(TicketService);
  private readonly destroyRef = inject(DestroyRef);

  readonly submitting = signal(false);
  readonly submissionState = signal<'success' | 'error' | null>(null);
  readonly createTicketForm = this.fb.nonNullable.group({
    ticketTitle: ['', [Validators.required, Validators.maxLength(200)]],
    ticketSubject: ['', [Validators.required, Validators.maxLength(1000)]],
    commentContent: ['', [Validators.required, Validators.maxLength(4000)]],
    attachments: this.fb.nonNullable.control<File[]>([]),
  });

  onFilesSelected(event: Event): void {
    const input = event.target;
    if (!(input instanceof HTMLInputElement)) return;

    const files = Array.from(input.files ?? []);
    const attachments = this.createTicketForm.controls.attachments;
    attachments.setValue([...attachments.value, ...files]);
    input.value = '';
  }

  removeAttachment(index: number): void {
    const attachments = this.createTicketForm.controls.attachments;
    attachments.setValue(attachments.value.filter((_, position) => position !== index));
  }

  onCreate(): void {
    if (this.submitting()) return;
    if (this.createTicketForm.invalid) {
      this.createTicketForm.markAllAsTouched();
      return;
    }

    this.submissionState.set(null);
    this.submitting.set(true);
    this.ticketService.createTicket(this.createTicketForm.getRawValue()).pipe(
      takeUntilDestroyed(this.destroyRef),
      finalize(() => this.submitting.set(false)),
    ).subscribe({
      next: (response) => {
        if (!response.data?.ticketId) {
          this.submissionState.set('error');
          return;
        }
        this.createTicketForm.reset();
        this.submissionState.set('success');
      },
      error: () => this.submissionState.set('error'),
    });
  }
}

import { Component } from '@angular/core';
import { Button, ButtonIcon, ButtonLabel } from 'primeng/button';
@Component({
  selector: 'app-backend-unavailable',
  imports: [Button, ButtonIcon, ButtonLabel],
  templateUrl: './backend-unavailable.html',
  styleUrl: './backend-unavailable.css',
})
export class BackendUnavailableComponent {
  reloadPage(): void {
    window.location.reload();
  }
}

import { LayoutService } from '@/core/Services/layout.service';
import { Component, inject, } from '@angular/core';


@Component({
  selector: 'app-sidebar',
  imports: [],
  templateUrl: './sidebar.html',
  styleUrl: './sidebar.css',
})
export class SidebarComponent {
  readonly layoutService = inject(LayoutService);
}

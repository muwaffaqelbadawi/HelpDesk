import { Component, } from '@angular/core';
import { TopbarComponent } from './components/topbar/topbar';
import { SidebarComponent } from './components/sidebar/sidebar';
import { RouterOutlet } from '@angular/router';
@Component({
  selector: 'app-root',
  imports: [TopbarComponent, SidebarComponent, RouterOutlet],
  templateUrl: './app.html',
  styleUrl: './app.css',
})
export class AppComponent {

}

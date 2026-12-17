import { MatDrawer } from '@angular/material/sidenav';
import { Component, inject } from '@angular/core';
import { HeaderComponent } from './components/header/header.component';
import { SidenavComponent } from './components/sidenav/sidenav.component';
import { PlayerService } from './services/player/player.service';
import { MatIconModule } from '@angular/material/icon';

@Component({
  selector: 'app-root',
  templateUrl: './app.html',
  styleUrls: ['./app.css'],
  imports: [HeaderComponent, SidenavComponent, MatIconModule]
})
export class App {
  protected readonly title = 'KochetovStreaming';
  public sidenav!: MatDrawer;

  readonly player = inject(PlayerService);

  public setSidenav(sidenav: MatDrawer): void {
    this.sidenav = sidenav;
  }
}

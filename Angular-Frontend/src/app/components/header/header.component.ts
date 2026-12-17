import { Component, Input, inject } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { MatDrawer } from '@angular/material/sidenav';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { AuthService } from '../../services/auth/auth.service';

@Component({
  selector: 'app-header',
  templateUrl: './header.component.html',
  styleUrls: ['./header.component.css'],
  imports: [RouterLink, MatToolbarModule, MatButtonModule, MatIconModule]
})
export class HeaderComponent {
  public title = 'KochetovStreaming';
  readonly auth = inject(AuthService);
  private readonly router = inject(Router);

  @Input()
  public sidenavDrawer!: MatDrawer;

  toggleSidenav(): void {
    this.sidenavDrawer.toggle();
  }

  logout(): void {
    this.auth.logout();
    this.router.navigate(['/login']);
  }
}

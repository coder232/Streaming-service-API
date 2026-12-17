import { Component, OnInit, Output, EventEmitter, ViewChild, inject } from '@angular/core';
import { MatSidenavModule, MatDrawer } from '@angular/material/sidenav';
import { MatListModule } from '@angular/material/list';
import { MatIconModule } from '@angular/material/icon';
import { RouterOutlet, RouterLink, RouterLinkActive } from '@angular/router';
import { AuthService } from '../../services/auth/auth.service';

@Component({
  selector: 'app-sidenav',
  templateUrl: './sidenav.component.html',
  styleUrls: ['./sidenav.component.css'],
  imports: [RouterOutlet, RouterLink, RouterLinkActive, MatSidenavModule, MatDrawer, MatListModule, MatIconModule]
})
export class SidenavComponent implements OnInit {
  readonly auth = inject(AuthService);

  @Output()
  public setSidenavControl: EventEmitter<MatDrawer> = new EventEmitter<MatDrawer>(true);

  @ViewChild('drawer', { static: true })
  public drawer!: MatDrawer;

  ngOnInit(): void {
    this.setSidenavControl.emit(this.drawer);
  }
}

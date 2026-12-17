import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { MatTabsModule } from '@angular/material/tabs';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { AuthService } from '../../services/auth/auth.service';
import { LookupsService } from '../../services/lookups/lookups.service';
import { SubscriptionLookup } from '../../models/lookup.models';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatTabsModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatButtonModule,
    MatIconModule,
    MatSnackBarModule
  ],
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.css']
})
export class LoginComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly auth = inject(AuthService);
  private readonly lookups = inject(LookupsService);
  private readonly router = inject(Router);
  private readonly snackBar = inject(MatSnackBar);

  readonly subscriptions = signal<SubscriptionLookup[]>([]);
  readonly hidePassword = signal(true);
  readonly hideRegPassword = signal(true);
  readonly errorMessage = signal('');
  readonly loading = signal(false);

  readonly loginForm = this.fb.nonNullable.group({
    username: ['', [Validators.required, Validators.minLength(2)]],
    password: ['', [Validators.required, Validators.minLength(6)]]
  });

  readonly registerForm = this.fb.nonNullable.group({
    username: ['', [Validators.required, Validators.minLength(3), Validators.maxLength(50)]],
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required, Validators.minLength(6)]],
    subscriptionId: [1, [Validators.required, Validators.min(1)]]
  });

  ngOnInit(): void {
    this.lookups.getSubscriptions().subscribe({
      next: (subs) => {
        this.subscriptions.set(subs);
        if (subs.length > 0) {
          this.registerForm.patchValue({ subscriptionId: subs[0].id });
        }
      },
      error: () => {
        this.subscriptions.set([
          { id: 1, benefits: 'Базовый тариф с рекламой', cost: 0, durationMonths: 1, hasAds: true },
          { id: 2, benefits: 'Без рекламы, офлайн-режим', cost: 9.99, durationMonths: 1, hasAds: false },
          { id: 3, benefits: 'Годовой премиум', cost: 99, durationMonths: 12, hasAds: false }
        ]);
      }
    });
  }

  fillDemo(username: string, password: string): void {
    this.loginForm.setValue({ username, password });
    this.errorMessage.set('');
  }

  onLoginSubmit(): void {
    if (this.loginForm.invalid) {
      this.loginForm.markAllAsTouched();
      return;
    }

    this.loading.set(true);
    this.errorMessage.set('');

    this.auth.login(this.loginForm.getRawValue()).subscribe({
      next: (res) => {
        this.loading.set(false);
        this.snackBar.open(`Добро пожаловать, ${res.username}!`, 'OK', { duration: 3000 });
        this.router.navigate(['/tracks']);
      },
      error: (err) => {
        this.loading.set(false);
        if (err.status === 401) {
          this.errorMessage.set('Неверное имя пользователя или пароль');
        } else {
          this.errorMessage.set(
            typeof err?.error === 'string' ? err.error : `Ошибка входа (${err.status || 'network error'})`
          );
        }
      }
    });
  }

  onRegisterSubmit(): void {
    if (this.registerForm.invalid) {
      this.registerForm.markAllAsTouched();
      return;
    }

    this.loading.set(true);
    this.errorMessage.set('');

    this.auth.register(this.registerForm.getRawValue()).subscribe({
      next: (res) => {
        this.loading.set(false);
        this.snackBar.open(`Пользователь ${res.username} зарегистрирован! Войдите в систему.`, 'OK', {
          duration: 3500
        });
        this.loginForm.patchValue({
          username: res.username,
          password: this.registerForm.getRawValue().password
        });
      },
      error: (err) => {
        this.loading.set(false);
        this.errorMessage.set(
          typeof err?.error === 'string' ? err.error : 'Ошибка регистрации. Проверьте данные.'
        );
      }
    });
  }
}

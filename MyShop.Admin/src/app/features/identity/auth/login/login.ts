import { Component, signal, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { Auth } from '../services/auth';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './login.html',
  styleUrl: './login.scss'
})
export class Login implements OnDestroy {
  currentStep = signal<number>(1);
  mobile = signal<string>('');
  otpCode = signal<string>('');
  password = signal<string>('');
  confirmPassword = signal<string>('');
  hasPassword = signal<boolean>(false);
  stepToken = signal<string>('');
  isLoading = signal<boolean>(false);
  errorMessage = signal<string>('');
  
  timeLeft = signal<number>(120);
  private timerInterval: any;

  constructor(
    private authService: Auth,
    private router: Router
  ) { }

  private startTimer() {
    this.timeLeft.set(120);
    if (this.timerInterval) clearInterval(this.timerInterval);
    
    this.timerInterval = setInterval(() => {
      if (this.timeLeft() > 0) {
        this.timeLeft.update(val => val - 1);
      } else {
        clearInterval(this.timerInterval);
      }
    }, 1000);
  }

  ngOnDestroy() {
    if (this.timerInterval) clearInterval(this.timerInterval);
  }

  requestOtp(): void {
    if (!this.mobile()) {
      this.errorMessage.set('لطفاً شماره موبایل را وارد کنید.');
      return;
    }

    this.isLoading.set(true);
    this.errorMessage.set('');

    this.authService.requestAdminOtp({ mobile: this.mobile() }).subscribe({
      next: (response) => {
        this.isLoading.set(false);
        this.currentStep.set(2);
        this.startTimer(); 
      },
      error: (error) => {
        this.isLoading.set(false);
        this.errorMessage.set('خطا در ارسال کد تأیید.');
      }
    });
  }

  verifyOtp(): void {
    if (!this.otpCode()) {
      this.errorMessage.set('لطفاً کد تأیید را وارد کنید.');
      return;
    }

    this.isLoading.set(true);
    this.errorMessage.set('');

    this.authService.verifyAdminOtp({ mobile: this.mobile(), code: this.otpCode() }).subscribe({
      next: (response) => {
        this.stepToken.set(response.stepToken);
        this.hasPassword.set(response.hasPassword);
        this.isLoading.set(false);
        this.currentStep.set(3);
        if (this.timerInterval) clearInterval(this.timerInterval); // توقف تایمر
      },
      error: (error) => {
        this.isLoading.set(false);
        this.errorMessage.set('کد تأیید نامعتبر یا منقضی شده است.');
      }
    });
  }

    /**
   * مرحله ۳: ورود نهایی با رمز عبور (یا تنظیم رمز اولیه)
   */
  adminLogin(): void {
    if (!this.password()) {
      this.errorMessage.set('لطفاً رمز عبور را وارد کنید.');
      return;
    }

if (!this.hasPassword() && this.password() !== this.confirmPassword()) {
      this.errorMessage.set('رمز عبور و تکرار آن مطابقت ندارند.');
      return;
    }

    this.isLoading.set(true);
    this.errorMessage.set('');

    this.authService.setFirstPassword({
      mobile: this.mobile(),
      password: this.password(),
      confirmPassword: this.confirmPassword(),
      stepToken: this.stepToken()
    }).subscribe({
      next: (response) => {
        this.isLoading.set(false);
        localStorage.setItem('accessToken', response.accessToken);
        localStorage.setItem('refreshToken', response.refreshToken);
        this.router.navigate(['/dashboard']);
      },
      error: (error) => {
        console.error('❌ خطا:', error);
        this.isLoading.set(false);
        this.errorMessage.set('رمز عبور نامعتبر است.');
      }
    });
  }
}
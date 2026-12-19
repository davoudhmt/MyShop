import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../../../environments/environment';

// --- تعریف DTOها برای تطابق دقیق با بک‌اند (Type-Safe) ---

export interface RequestOtpDto {
  mobile: string;
}

export interface VerifyOtpDto {
  mobile: string;
  code: string;
}

export interface AdminPasswordLoginDto {
  mobile: string;
  password: string;
  stepToken: string;
}

export interface StepTokenResultDto {
  stepToken: string;
  expiration: string;
  hasPassword: boolean;
}

export interface TokenResultDto {
  userId: number;
  accessToken: string;
  refreshToken: string;
  accessTokenExpiration: string;
  refreshTokenExpiration: string;
}

export interface SetFirstPasswordDto {
  mobile: string;
  password: string;
  confirmPassword: string;
  stepToken: string;
}

// --- تعریف سرویس ---

@Injectable({
  providedIn: 'root'
})
export class Auth {
  private apiUrl = `${environment.apiUrl}/auth`;

  constructor(private http: HttpClient) { }

  /**
   * مرحله ۱: درخواست OTP مخصوص ادمین
   */
  requestAdminOtp(dto: RequestOtpDto): Observable<any> {
    return this.http.post(`${this.apiUrl}/request-admin-otp`, dto);
  }

  /**
   * مرحله ۲: تأیید OTP و دریافت StepToken
   */
  verifyAdminOtp(dto: VerifyOtpDto): Observable<StepTokenResultDto> {
    return this.http.post<StepTokenResultDto>(`${this.apiUrl}/verify-admin-otp`, dto);
  }

  /**
   * مرحله ۳: ورود نهایی با رمز عبور و StepToken
   */
  adminLogin(dto: AdminPasswordLoginDto): Observable<TokenResultDto> {
    return this.http.post<TokenResultDto>(`${this.apiUrl}/admin-login`, dto);
  }

    setFirstPassword(dto: SetFirstPasswordDto): Observable<TokenResultDto> {
    return this.http.post<TokenResultDto>(`${this.apiUrl}/set-first-password`, dto);
  }
}
import { Component } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatInputModule } from '@angular/material/input';
import { passwordVerification } from './passwordVerification';
import { MatIconModule } from '@angular/material/icon';
import { passwordValidators } from './passwordValidation';
import { ApiService, LoginSuccessResponse, RegisterRequest } from '../../services/api.service';
import { HttpErrorResponse } from '@angular/common/http';
import { Router } from '@angular/router';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [
    ReactiveFormsModule,
    MatInputModule,
    MatButtonModule,
    MatIconModule
  ],
  templateUrl: './register.component.html',
  styleUrl: './register.component.css'
})
export class RegisterComponent {
  showPassword = false;
  showPasswordCheck = false;
  isSubmitting = false;
  debugMessage = '';

  formGroup: FormGroup;

  constructor(private formBuilder: FormBuilder, private apiService: ApiService, private router: Router) {
    this.formGroup = this.formBuilder.group(
      {
        courriel: ['', [Validators.required, Validators.email]],
        nom: ['', [Validators.required]],
        password: ['', [Validators.required, ...passwordValidators]],
        passwordCheck: ['', [Validators.required, ]],
      },
      { validators: passwordVerification() }
    );
  }

  async onSubmit() {
    if (this.formGroup.invalid || this.isSubmitting) {
      return;
    }

    this.isSubmitting = true;
    this.debugMessage = '';

    const courrielControl = this.formGroup.get('courriel');
    const nomControl = this.formGroup.get('nom');
    const courriel = this.formGroup.get('courriel')?.value;
    const nom = this.formGroup.get('nom')?.value;
    const password = this.formGroup.get('password')?.value;
    const passwordCheck = this.formGroup.get('passwordCheck')?.value;

    try {
      const payload: RegisterRequest = {
        Username: nom,
        Email: courriel,
        Password: password,
        PasswordConfirm: passwordCheck
      };

      const loginResult = await this.apiService.registerUser(payload);
      this.persistAuthSession(loginResult);
      this.debugMessage = 'Register succeeded.';
      await this.router.navigate(['/home']);
    } catch (error) {
      const httpError = error as HttpErrorResponse;
      const errorText = JSON.stringify(httpError.error ?? '').toLowerCase();
      const isDuplicateUserName = errorText.includes('duplicateusername');
      const isDuplicateEmail = errorText.includes('duplicateemail');
      const isUserExistsError = isDuplicateUserName || isDuplicateEmail || httpError.status === 409 || errorText.includes('already taken') || errorText.includes('already exists');

      if (isUserExistsError) {
        courrielControl?.setErrors({ ...(courrielControl.errors ?? {}), userExists: true });
        nomControl?.setErrors({ ...(nomControl.errors ?? {}), userExists: true });
        this.debugMessage = 'Register blocked: user already exists.';
      } else {
        this.debugMessage = 'Register failed due to a server error.';
      }

      console.error('[Register] Error while creating user', error);
    } finally {
      this.isSubmitting = false;
    }
  }
  async login() {
    await this.router.navigate(['/login']);
  }

  private persistAuthSession(loginResult: LoginSuccessResponse) {
  const token = loginResult.Token ?? loginResult.token ?? '';
  sessionStorage.setItem('authToken', token);
  sessionStorage.setItem('playerId', String(loginResult.PlayerId ?? loginResult.playerId ?? ''));
  sessionStorage.setItem('playerName', loginResult.PlayerName ?? loginResult.playerName ?? '');
  sessionStorage.setItem('loginSuccess', JSON.stringify(loginResult));
  }
}


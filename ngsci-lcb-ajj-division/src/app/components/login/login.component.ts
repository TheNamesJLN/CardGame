import { Component } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatInputModule } from '@angular/material/input';
import { HttpErrorResponse } from '@angular/common/http';
import { Router } from '@angular/router';
import { ApiService, LoginRequest, LoginSuccessResponse } from '../../services/api.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [
    ReactiveFormsModule,
    MatInputModule,
    MatButtonModule,
  ],
  templateUrl: './login.component.html',
  styleUrl: './login.component.css'
})
export class LoginComponent {

  formGroup: FormGroup;
  isSubmitting = false;
  debugMessage = '';

  constructor(private formBuilder: FormBuilder, private apiService: ApiService, public router: Router,) {
    this.formGroup = this.formBuilder.group(
      {
        password: ['', [Validators.required]],
        nom: ['', [Validators.required]],
      },
    );
  }

  async onSubmit() {
    if (this.formGroup.invalid || this.isSubmitting) {
      return;
    }

    this.isSubmitting = true;
    this.debugMessage = '';

    const nom = this.formGroup.get('nom')?.value;
    const password = this.formGroup.get('password')?.value;

    try {
      const payload: LoginRequest = {
        Username: nom,
        Password: password
      };

      const loginResult = await this.apiService.loginUser(payload);
      this.persistAuthSession(loginResult);
      this.debugMessage = 'Connexion reussie.';
      await this.router.navigate(['/home']);
    } catch (error) {
      const httpError = error as HttpErrorResponse;
      this.debugMessage = httpError.status === 401
        ? 'Nom d\'utilisateur ou mot de passe invalide.'
        : 'Connexion impossible, erreur serveur.';
      console.error('[Login] Error while logging in', error);
    } finally {
      this.isSubmitting = false;
    }
  }

  async register() {
    await this.router.navigate(['/register']);
  }

  private persistAuthSession(loginResult: LoginSuccessResponse) {
    const token = loginResult.Token ?? loginResult.token ?? '';
    const playerId = loginResult.PlayerId ?? loginResult.playerId;
    const playerName = loginResult.PlayerName ?? loginResult.playerName ?? '';

    sessionStorage.setItem('authToken', token);
    if (playerId !== undefined && playerId !== null) {
      sessionStorage.setItem('playerId', String(playerId));
    }
    sessionStorage.setItem('playerName', playerName);
    sessionStorage.setItem('loginSuccess', JSON.stringify(loginResult));
  }
}

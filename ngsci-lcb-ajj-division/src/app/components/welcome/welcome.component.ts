import { Component, OnInit } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { LoginComponent } from '../login/login.component';

@Component({
  selector: 'app-welcome',
  standalone: true,
  imports: [LoginComponent, RouterLink, MatButtonModule],
  templateUrl: './welcome.component.html',
  styleUrls: ['./welcome.component.css']
})
export class WelcomeComponent implements OnInit {

  constructor(private router: Router) {}

  ngOnInit() {
    const token = sessionStorage.getItem('authToken');
    if (token && token !== 'undefined' && token !== 'null') {
      this.router.navigate(['/home']);
    }
  }
}

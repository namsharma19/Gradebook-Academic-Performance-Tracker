import { Component, inject, OnInit } from '@angular/core';
import { AuthService } from '../../services/auth';
import { GradeService } from '../../services/grade';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-dashboard',
  imports: [CommonModule, RouterLink],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.css'
})
export class Dashboard implements OnInit {
  authService = inject(AuthService);
  private gradeService = inject(GradeService);

  studentResults: any = { subjects: [], overallAverage: 0 };
  isLoading = false;

  get isStudent() {
    return this.authService.hasRole('Student');
  }

  get isTeacher() {
    return this.authService.hasRole('Teacher') || this.authService.hasRole('Admin');
  }

  ngOnInit() {
    if (this.isStudent) {
      this.loadStudentDashboard();
    }
  }

  loadStudentDashboard() {
    this.isLoading = true;
    this.gradeService.getDashboard().subscribe({
      next: (data) => {
        this.studentResults = data;
        this.isLoading = false;
      },
      error: (error) => {
        console.error('Error loading dashboard', error);
        this.isLoading = false;
      }
    });
  }
}

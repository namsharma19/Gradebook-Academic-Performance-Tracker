import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { GradeService } from '../../services/grade';
import { DataService } from '../../services/data';
import { TermService, AcademicTerm } from '../../services/term';

@Component({
  selector: 'app-grade-history',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './grade-history.html'
})
export class GradeHistory implements OnInit {
  private fb = inject(FormBuilder);
  private gradeService = inject(GradeService);
  private dataService = inject(DataService);
  private termService = inject(TermService);

  terms: AcademicTerm[] = [];
  subjects = this.dataService.getSubjects();
  history: any[] = [];
  isLoading = false;

  filterForm: FormGroup = this.fb.group({
    termId: [''],
    subjectId: [''],
    studentName: ['']
  });

  ngOnInit() {
    this.termService.getTerms().subscribe(data => {
      this.terms = data;
      if (this.terms.length > 0) {
        const active = this.terms.find(t => t.isActive);
        this.filterForm.patchValue({ termId: active ? active.id : this.terms[0].id });
        this.fetchHistory();
      }
    });
  }

  fetchHistory() {
    const { termId, subjectId, studentName } = this.filterForm.value;
    if (!termId) return;

    this.isLoading = true;
    this.gradeService.getHistoricalGrades(termId, subjectId || undefined, studentName).subscribe({
      next: (data) => {
        this.history = data;
        this.isLoading = false;
      },
      error: () => {
        this.isLoading = false;
      }
    });
  }

  onFilter() {
    this.fetchHistory();
  }
}

import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { TermService, AcademicTerm } from '../../services/term';

@Component({
  selector: 'app-term-management',
  standalone: true,
  imports: [CommonModule, FormsModule, ReactiveFormsModule],
  templateUrl: './term-management.html',
  styleUrl: './term-management.css'
})
export class TermManagement implements OnInit {
  private fb = inject(FormBuilder);
  private termService = inject(TermService);

  terms: AcademicTerm[] = [];
  form: FormGroup;
  editingId: number | null = null;
  isLoading = false;
  message = '';
  isError = false;

  constructor() {
    this.form = this.fb.group({
      name: ['', [Validators.required]],
      startDate: ['', [Validators.required]],
      endDate: ['', [Validators.required]],
      isActive: [false]
    });
  }

  ngOnInit() {
    this.loadTerms();
  }

  loadTerms() {
    this.termService.getTerms().subscribe(res => this.terms = res);
  }

  onSubmit() {
    if (this.form.invalid) return;

    this.isLoading = true;
    const term = this.form.value;

    if (this.editingId) {
      this.termService.updateTerm(this.editingId, { ...term, id: this.editingId }).subscribe({
        next: () => {
          this.isLoading = false;
          this.message = 'Term updated successfully.';
          this.isError = false;
          this.editingId = null;
          this.form.reset();
          this.loadTerms();
        },
        error: (err) => {
          this.isLoading = false;
          this.isError = true;
          this.message = err.error?.message || 'Failed to update term.';
        }
      });
    } else {
      this.termService.createTerm(term).subscribe({
        next: () => {
          this.isLoading = false;
          this.message = 'Term created successfully.';
          this.isError = false;
          this.form.reset();
          this.loadTerms();
        },
        error: (err) => {
          this.isLoading = false;
          this.isError = true;
          this.message = err.error?.message || 'Failed to create term.';
        }
      });
    }
  }

  editTerm(t: AcademicTerm) {
    this.editingId = t.id;
    this.form.patchValue({
      name: t.name,
      startDate: t.startDate.split('T')[0],
      endDate: t.endDate.split('T')[0],
      isActive: t.isActive
    });
  }

  deleteTerm(id: number) {
    if (!confirm('Are you sure you want to delete this term? This will only work if there are no grades assigned to it.'))
      return;

    this.termService.deleteTerm(id).subscribe({
      next: () => {
        this.message = 'Term deleted successfully.';
        this.isError = false;
        this.loadTerms();
      },
      error: (err) => {
        this.isError = true;
        this.message = err.error?.message || 'Failed to delete term.';
      }
    });
  }

  cancelEdit() {
    this.editingId = null;
    this.form.reset();
  }
}

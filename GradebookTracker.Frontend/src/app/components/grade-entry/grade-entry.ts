import { Component, inject, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { GradeService, GradeEntryRequest } from '../../services/grade';
import { DataService } from '../../services/data';
import { TermService, AcademicTerm } from '../../services/term';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-grade-entry',
  imports: [ReactiveFormsModule, CommonModule],
  templateUrl: './grade-entry.html',
  styleUrl: './grade-entry.css'
})
export class GradeEntry implements OnInit {
  private fb = inject(FormBuilder);
  private gradeService = inject(GradeService);
  private dataService = inject(DataService);
  private termService = inject(TermService);

  subjects = this.dataService.getSubjects();
  students: any[] = [];
  assessmentTypes: any[] = [];
  weightings: any[] = [];
  terms: AcademicTerm[] = [];
  selectedSubjectId: number | null = null;
  
  form: FormGroup = this.fb.group({
    termId: ['', Validators.required],
    subjectId: ['', Validators.required],
    studentId: ['', Validators.required],
    assessmentType: ['', Validators.required],
    score: ['', [Validators.required, Validators.min(0), Validators.max(100)]]
  });

  isLoading = false;
  message = '';
  isError = false;

  entries: any[] = []; 
  editingId: number | null = null;
  isCorrection = false;
  selectedEntryIds: Set<number> = new Set();

  ngOnInit() {
    this.gradeService.getStudents().subscribe(data => {
      this.students = data;
    });

    this.termService.getTerms().subscribe(data => {
      this.terms = data;
      const active = this.terms.find(t => t.isActive);
      if (active) this.form.patchValue({ termId: active.id });
      else if (this.terms.length > 0) this.form.patchValue({ termId: this.terms[0].id });
    });

    this.form.get('subjectId')?.valueChanges.subscribe(val => {
      this.selectedSubjectId = parseInt(val, 10);
      this.selectedEntryIds.clear();
      this.loadEntries(this.selectedSubjectId);
      this.loadWeightings(this.selectedSubjectId);
    });
  }

  loadWeightings(subjectId: number) {
    this.gradeService.getWeightings(subjectId).subscribe((data: any) => {
      const weights = data.weightings || [];
      this.assessmentTypes = weights.map((w: any) => ({
        name: w.assessmentType,
        weight: w.weightPercentage,
        displayName: `${w.assessmentType} (${w.weightPercentage}%)`
      }));
    });
  }

  loadEntries(subjectId: number) {
    this.gradeService.getEntries(subjectId).subscribe(data => {
      this.entries = data;
    });
  }

  toggleSelection(id: number) {
    if (this.selectedEntryIds.has(id)) {
      this.selectedEntryIds.delete(id);
    } else {
      this.selectedEntryIds.add(id);
    }
  }

  toggleAll(event: any) {
    if (event.target.checked) {
      this.entries.filter(e => !e.isPublished).forEach(e => this.selectedEntryIds.add(e.id));
    } else {
      this.selectedEntryIds.clear();
    }
  }

  editEntry(e: any) {
    this.editingId = e.id;
    this.isCorrection = e.isPublished;
    this.form.patchValue({
      termId: e.termId,
      subjectId: e.subjectId,
      studentId: e.studentId,
      assessmentType: e.assessmentType,
      score: e.score
    });
  }

  cancelEdit() {
    this.editingId = null;
    this.isCorrection = false;
    this.form.patchValue({ score: '' });
  }

  deleteEntry(id: number) {
    if (!confirm('Are you sure you want to delete this grade?')) return;
    this.gradeService.deleteEntry(id).subscribe(() => {
      this.entries = this.entries.filter(e => e.id !== id);
      this.selectedEntryIds.delete(id);
    });
  }

  onSubmit() {
    if (this.form.invalid) return;
    
    this.isLoading = true;
    const req: GradeEntryRequest = {
      studentId: parseInt(this.form.value.studentId, 10),
      subjectId: parseInt(this.form.value.subjectId, 10),
      termId: parseInt(this.form.value.termId, 10),
      assessmentType: this.form.value.assessmentType,
      score: this.form.value.score
    };

    if (this.editingId) {
      this.gradeService.updateEntry(this.editingId, req).subscribe({
        next: (res) => {
          this.isLoading = false;
          this.editingId = null;
          this.isCorrection = false;
          this.message = res.isPublished ? 'Grade correction saved.' : 'Grade entry updated.';
          this.loadEntries(this.selectedSubjectId!);
          this.form.patchValue({ score: '' });
        },
        error: (err) => {
          this.isLoading = false;
          this.isError = true;
          this.message = err.error?.message || 'Failed to update grade.';
        }
      });
    } else {
      this.gradeService.createEntry(req).subscribe({
        next: (res) => {
          this.isLoading = false;
          this.isError = false;
          this.message = 'Grade entry saved.';
          this.entries.unshift(res);
          this.form.patchValue({ score: '' });
        },
        error: (err) => {
          this.isLoading = false;
          this.isError = true;
          this.message = err.error?.message || 'Failed to save grade.';
        }
      });
    }
  }

  publishGrades() {
    if (!this.selectedSubjectId) return;
    
    const idsToPublish = Array.from(this.selectedEntryIds);
    if (idsToPublish.length === 0) {
      // If nothing selected, publish all drafts for this subject
      if (!confirm('No individual entries selected. Publish ALL drafts for this subject?')) return;
    }

    this.isLoading = true;
    this.gradeService.publishGrades(this.selectedSubjectId, idsToPublish.length > 0 ? idsToPublish : undefined).subscribe({
      next: (res) => {
        this.isLoading = false;
        this.isError = false;
        this.message = res.message || 'Grades published and emails sent.';
        this.selectedEntryIds.clear();
        this.loadEntries(this.selectedSubjectId!);
      },
      error: (err) => {
        this.isLoading = false;
        this.isError = true;
        this.message = 'Failed to publish grades.';
      }
    });
  }
}

import { Component, inject, OnInit } from '@angular/core';
import { FormArray, FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { GradeService, WeightingRequest } from '../../services/grade';
import { DataService } from '../../services/data';
import { TermService, AcademicTerm } from '../../services/term';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-assessment-weighting',
  imports: [ReactiveFormsModule, CommonModule],
  templateUrl: './assessment-weighting.html',
  styleUrl: './assessment-weighting.css'
})
export class AssessmentWeighting implements OnInit {
  private fb = inject(FormBuilder);
  private gradeService = inject(GradeService);
  private dataService = inject(DataService);
  private termService = inject(TermService);

  subjects = this.dataService.getSubjects();
  terms: AcademicTerm[] = [];
  selectedSubjectId: number | null = null;

  form: FormGroup = this.fb.group({
    subjectId: ['', Validators.required],
    termId: ['', Validators.required],
    weightings: this.fb.array([]),
    a_Threshold: [90, [Validators.required, Validators.min(0), Validators.max(100)]],
    b_Threshold: [80, [Validators.required, Validators.min(0), Validators.max(100)]],
    c_Threshold: [70, [Validators.required, Validators.min(0), Validators.max(100)]],
    d_Threshold: [60, [Validators.required, Validators.min(0), Validators.max(100)]],
    passThreshold: [60, [Validators.required, Validators.min(0), Validators.max(100)]]
  });

  isLoading = false;
  message = '';
  isError = false;

  get weightings() {
    return this.form.get('weightings') as FormArray;
  }

  ngOnInit() {
    this.termService.getTerms().subscribe(data => {
      this.terms = data;
      const active = this.terms.find(t => t.isActive);
      if (active) this.form.patchValue({ termId: active.id });
      else if (this.terms.length > 0) this.form.patchValue({ termId: this.terms[0].id });
    });

    this.form.get('subjectId')?.valueChanges.subscribe(val => {
      this.selectedSubjectId = val;
      this.loadExistingWeightings();
    });

    this.form.get('termId')?.valueChanges.subscribe(() => {
      this.loadExistingWeightings();
    });
  }

  loadExistingWeightings() {
    const subjectId = this.form.value.subjectId;
    const termId = this.form.value.termId;
    if (!subjectId) return;

    this.isLoading = true;
    this.gradeService.getWeightings(subjectId, termId).subscribe({
      next: (data: any) => {
        const weightings = data.weightings;
        const subject = data.subject;

        this.weightings.clear();
        if (weightings.length) {
          weightings.forEach((w: any) => this.addWeighting(w.assessmentType, w.weightPercentage));
        } else {
          this.addWeighting('Exam', 40);
          this.addWeighting('Assignment', 30);
          this.addWeighting('Practical', 20);
          this.addWeighting('Participation', 10);
        }

        if (subject) {
          this.form.patchValue({
            a_Threshold: subject.a_Threshold,
            b_Threshold: subject.b_Threshold,
            c_Threshold: subject.c_Threshold,
            d_Threshold: subject.d_Threshold,
            passThreshold: subject.passThreshold
          });
        }
        this.isLoading = false;
      },
      error: () => this.isLoading = false
    });
  }

  addWeighting(type = '', weight = 0) {
    this.weightings.push(this.fb.group({
      assessmentType: [type, Validators.required],
      weightPercentage: [weight, [Validators.required, Validators.min(0), Validators.max(100)]]
    }));
  }

  removeWeighting(index: number) {
    this.weightings.removeAt(index);
  }

  get totalWeight() {
    return this.weightings.controls.reduce((sum, ctrl) => sum + (ctrl.value.weightPercentage || 0), 0);
  }

  onSubmit() {
    if (this.form.invalid) return;
    
    const subjectId = this.form.value.subjectId;
    const termId = this.form.value.termId;
    const reqs: WeightingRequest[] = this.form.value.weightings;

    if (this.totalWeight !== 100) {
      this.isError = true;
      this.message = 'Total weight must equal 100%. Currently: ' + this.totalWeight + '%';
      return;
    }

    this.isLoading = true;
    
    const thresholds = {
      a_Threshold: this.form.value.a_Threshold,
      b_Threshold: this.form.value.b_Threshold,
      c_Threshold: this.form.value.c_Threshold,
      d_Threshold: this.form.value.d_Threshold,
      passThreshold: this.form.value.passThreshold
    };

    // Parallel calls to save both weightings and thresholds
    this.gradeService.setWeightings(subjectId, reqs, termId).subscribe({
      next: () => {
        this.gradeService.updateThresholds(subjectId, thresholds).subscribe({
          next: (res) => {
            this.isLoading = false;
            this.isError = false;
            this.message = 'Configurations updated successfully.';
          },
          error: (err) => {
            this.isLoading = false;
            this.isError = true;
            this.message = 'Weightings saved, but failed to save thresholds.';
          }
        });
      },
      error: (err) => {
        this.isLoading = false;
        this.isError = true;
        this.message = err.error?.message || 'Failed to save configurations.';
      }
    });
  }
}

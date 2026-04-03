import { Component, inject, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { AuditService, AuditLogItem, AuditSummary } from '../../services/audit';
import { GradeService } from '../../services/grade';
import { DataService } from '../../services/data';
import { CommonModule, DatePipe } from '@angular/common';

@Component({
  selector: 'app-admin-audit',
  imports: [ReactiveFormsModule, CommonModule, DatePipe],
  templateUrl: './admin-audit.html',
  styleUrl: './admin-audit.css'
})
export class AdminAudit implements OnInit {
  private fb = inject(FormBuilder);
  private auditService = inject(AuditService);
  private gradeService = inject(GradeService);
  private dataService = inject(DataService);

  logs: AuditLogItem[] = [];
  summary: AuditSummary | null = null;
  isLoading = false;
  totalCount = 0;
  currentPage = 1;
  pageSize = 25;

  subjects: any[] = [];
  students: any[] = [];

  readonly eventTypes = ['Create', 'Edit', 'Correct', 'Delete', 'Publish'];

  filterForm: FormGroup = this.fb.group({
    eventType: [''],
    referenceType: [''],
    referenceId: [''],
    studentId: [''],
    subjectId: [''],
    startDate: [''],
    endDate: ['']
  });

  get totalPages(): number {
    return Math.ceil(this.totalCount / this.pageSize);
  }

  ngOnInit() {
    this.loadSummary();
    this.fetchLogs();
    this.gradeService.getStudents().subscribe(d => this.students = d);
    this.subjects = this.dataService.getSubjects();
  }

  loadSummary() {
    this.auditService.getSummary().subscribe({
      next: (s) => this.summary = s,
      error: () => {}
    });
  }

  fetchLogs() {
    this.isLoading = true;
    const v = this.filterForm.value;

    this.auditService.getLogs(
      v.eventType || undefined,
      v.referenceType || undefined,
      v.referenceId ? parseInt(v.referenceId) : undefined,
      v.startDate || undefined,
      v.endDate || undefined,
      v.studentId ? parseInt(v.studentId) : undefined,
      v.subjectId ? parseInt(v.subjectId) : undefined,
      this.currentPage,
      this.pageSize
    ).subscribe({
      next: (res) => {
        this.logs = res.data;
        this.totalCount = res.totalCount;
        this.isLoading = false;
      },
      error: () => { this.isLoading = false; }
    });
  }

  onFilter() {
    this.currentPage = 1;
    this.fetchLogs();
  }

  reset() {
    this.filterForm.reset();
    this.currentPage = 1;
    this.fetchLogs();
  }

  prevPage() {
    if (this.currentPage > 1) { this.currentPage--; this.fetchLogs(); }
  }

  nextPage() {
    if (this.currentPage < this.totalPages) { this.currentPage++; this.fetchLogs(); }
  }

  badgeClass(type: string): string {
    switch (type) {
      case 'Create': return 'badge-create';
      case 'Edit':   return 'badge-edit';
      case 'Correct': return 'badge-correct';
      case 'Delete': return 'badge-delete';
      case 'Publish': return 'badge-publish';
      default: return '';
    }
  }
}

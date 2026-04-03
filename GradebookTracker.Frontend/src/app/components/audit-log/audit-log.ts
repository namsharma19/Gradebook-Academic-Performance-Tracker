import { Component, inject, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { AuditService, AuditLogItem } from '../../services/audit';
import { GradeService } from '../../services/grade';
import { DataService } from '../../services/data';
import { CommonModule, DatePipe } from '@angular/common';

@Component({
  selector: 'app-audit-log',
  imports: [ReactiveFormsModule, CommonModule, DatePipe],
  providers: [DatePipe],
  templateUrl: './audit-log.html',
  styleUrl: './audit-log.css'
})
export class AuditLog implements OnInit {
  private fb = inject(FormBuilder);
  private auditService = inject(AuditService);
  private gradeService = inject(GradeService);
  private dataService = inject(DataService);
  
  logs: AuditLogItem[] = [];
  isLoading = false;
  totalCount = 0;
  currentPage = 1;
  pageSize = 25;

  students: any[] = [];
  subjects: any[] = [];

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
    this.fetchLogs();
    this.gradeService.getStudents().subscribe(d => this.students = d);
    this.subjects = this.dataService.getSubjects();
  }

  fetchLogs() {
    this.isLoading = true;
    const vals = this.filterForm.value;
    
    this.auditService.getLogs(
      vals.eventType || undefined,
      vals.referenceType || undefined,
      vals.referenceId ? parseInt(vals.referenceId, 10) : undefined,
      vals.startDate || undefined,
      vals.endDate || undefined,
      vals.studentId ? parseInt(vals.studentId, 10) : undefined,
      vals.subjectId ? parseInt(vals.subjectId, 10) : undefined,
      this.currentPage,
      this.pageSize
    ).subscribe({
      next: (data) => {
        this.logs = data.data;
        this.totalCount = data.totalCount;
        this.isLoading = false;
      },
      error: () => {
        this.isLoading = false;
      }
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
    if (this.currentPage > 1) { 
      this.currentPage--; 
      this.fetchLogs(); 
    }
  }

  nextPage() {
    if (this.currentPage < this.totalPages) { 
      this.currentPage++; 
      this.fetchLogs(); 
    }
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

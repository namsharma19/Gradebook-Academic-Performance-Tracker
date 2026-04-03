import { Routes } from '@angular/router';
import { Login } from './components/login/login';
import { Register } from './components/register/register';
import { Dashboard } from './components/dashboard/dashboard';
import { GradeEntry } from './components/grade-entry/grade-entry';
import { AssessmentWeighting } from './components/assessment-weighting/assessment-weighting';
import { AuditLog } from './components/audit-log/audit-log';
import { AdminAudit } from './components/admin-audit/admin-audit';
import { GradeHistory } from './components/grade-history/grade-history';
import { TermManagement } from './components/term-management/term-management';
import { authGuard } from './guards/auth-guard';
import { adminGuard } from './guards/admin-guard';

export const routes: Routes = [
  { path: '', redirectTo: 'login', pathMatch: 'full' },
  { path: 'login', component: Login },
  { path: 'register', component: Register },
  { path: 'dashboard', component: Dashboard, canActivate: [authGuard] },
  { path: 'grade-entry', component: GradeEntry, canActivate: [authGuard] },
  { path: 'assessment-weighting', component: AssessmentWeighting, canActivate: [authGuard] },
  { path: 'term-management', component: TermManagement, canActivate: [authGuard] },
  { path: 'grade-history', component: GradeHistory, canActivate: [authGuard] },
  { path: 'audit-log', component: AuditLog, canActivate: [authGuard] },
  { path: 'admin-audit', component: AdminAudit, canActivate: [adminGuard] },
  { path: '**', redirectTo: 'dashboard' }
];

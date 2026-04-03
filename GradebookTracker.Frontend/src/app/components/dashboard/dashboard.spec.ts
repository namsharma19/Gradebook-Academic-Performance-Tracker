import { TestBed, ComponentFixture } from '@angular/core/testing';
import { Dashboard } from './dashboard';
import { HttpClientTestingModule } from '@angular/common/http/testing';
import { ActivatedRoute } from '@angular/router';
import { of } from 'rxjs';
import { AuthService } from '../../services/auth';
import { GradeService } from '../../services/grade';

describe('Dashboard Component', () => {
  let component: Dashboard;
  let fixture: ComponentFixture<Dashboard>;
  let mockAuthService: any;
  let mockGradeService: any;

  beforeEach(async () => {
    mockAuthService = {
      hasRole: (role: string) => true,
      currentUser: () => ({ name: 'Test Student', role: 'Student' })
    };
    
    // Simulating grades for the dashboard
    mockGradeService = {
      getDashboard: () => of({ 
        subjects: [{ subjectName: 'Mathematics', cumulativeScore: 25, letterGrade: 'D', isPassing: true, entries: [] }],
        overallAverage: 25
      })
    };

    await TestBed.configureTestingModule({
      imports: [Dashboard, HttpClientTestingModule],
      providers: [
        { provide: AuthService, useValue: mockAuthService },
        { provide: GradeService, useValue: mockGradeService },
        { provide: ActivatedRoute, useValue: { params: of({}) } }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(Dashboard);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should display the dashboard and calculate correct status', () => {
    const compiled = fixture.nativeElement as HTMLElement;
    // Check if Mathematics and D grade are rendered
    expect(compiled.querySelector('h4')?.textContent?.toUpperCase().trim()).toContain('MATHEMATICS');
    expect(compiled.querySelector('.grid .badge-primary')?.textContent).toContain('D');
    // Verify cumulative score is shown
    expect(compiled.querySelector('.badge-success')?.textContent).toContain('25%');
  });
});

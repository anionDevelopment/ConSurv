import { ComponentFixture, TestBed } from '@angular/core/testing';

import { UserAreaContainerComponent } from './user-area-container.component';
import { UserDataService } from '../../../services/user-data.service';
import { Router } from '@angular/router';
import { of } from 'rxjs';
import { UserIconComponent } from '../user-icon/user-icon.component';
import { Component, ChangeDetectionStrategy } from '@angular/core';
import { MatDividerModule } from '@angular/material/divider';

@Component({
  selector: 'app-user-icon',
  standalone: false,
  changeDetection: ChangeDetectionStrategy.Eager,
  template: '<span>app-user-icon-container-mock</span>'
})
class MockUserIconComponent { }

describe('UserAreaContainerComponent', () => {
  let component: UserAreaContainerComponent;
  let fixture: ComponentFixture<UserAreaContainerComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [
        MatDividerModule,
      ],
      declarations: [
        MockUserIconComponent,
        UserAreaContainerComponent,
      ],
      providers: [
        {
          provide: UserDataService,
          useValue: {
            userIsAdmin: () => of(true),
          }
        },
        {
          provide: Router,
          useValue: {
            url: "user/cameras",
          },
        },
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(UserAreaContainerComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should show the link to the admin-area to an administrator', () => {
    // arrange
    component.userIsAdmin = true;

    // act
    fixture.detectChanges();

    // assert
    expect(fixture.nativeElement.querySelector('.admin-area-link')).not.toBeNull();
  });

  it('should not show the link to the admin-area to a user who is not an administrator', () => {
    // arrange
    component.userIsAdmin = false;

    // act
    fixture.detectChanges();

    // assert
    expect(fixture.nativeElement.querySelector('.admin-area-link')).toBeNull();
  });
});

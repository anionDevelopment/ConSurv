import { ComponentFixture, TestBed } from '@angular/core/testing';
import type { Mock } from 'vitest';
import { of } from 'rxjs';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { StorageService } from '../../../services/storage.service';

import { AdminDashboardComponent } from './admin-dashboard.component';
import { FrameWorkComponent } from '../../home-page/frame-work/frame-work.component';
import { AdminAreaContainerComponent } from '../admin-area-container/admin-area-container.component';
import { ProfilePictureService } from '../../../generated/con-surv-backend';
import { Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { NoopAnimationsModule } from '@angular/platform-browser/animations';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatDividerModule } from '@angular/material/divider';
import { MatCardModule } from '@angular/material/card';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { HomePageModule } from '../../home-page/home-page.module';

describe('AdminDashboardComponent', () => {
  let component: AdminDashboardComponent;
  let fixture: ComponentFixture<AdminDashboardComponent>;

  let profilePictureServiceMock: { aPIV3ProfilePictureControllerGetProfilePicturesFromGravatarAreEnabledGet: Mock, aPIV3ProfilePictureControllerSetProfilePicturesFromGravatarAreEnabledPut: Mock };

  beforeEach(async () => {
    profilePictureServiceMock = {
      aPIV3ProfilePictureControllerGetProfilePicturesFromGravatarAreEnabledGet: vi.fn().mockReturnValue(of(true)),
      aPIV3ProfilePictureControllerSetProfilePicturesFromGravatarAreEnabledPut: vi.fn().mockReturnValue(of(null)),
    };
    await TestBed.configureTestingModule({
      imports: [
        MatCheckboxModule,
        CommonModule,
        HomePageModule,
        NoopAnimationsModule,
        ReactiveFormsModule,
        FormsModule,
        MatFormFieldModule,
        MatDividerModule,
        MatCardModule,
        MatInputModule,
        MatButtonModule,
        MatIconModule,
      ],
      declarations: [
        FrameWorkComponent,
        AdminAreaContainerComponent,
        AdminDashboardComponent,
      ],
      providers: [
        {
          provide: ProfilePictureService,
          useValue: profilePictureServiceMock,
        },
        {
          provide: StorageService,
          useValue: {
            getAccessToken: () => 'accesstoken1',
            hasAccessToken: () => false,
          }
        },
        {
          provide: Router,
          useValue: {
            url: "admin/dashboard",
          },
        }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(AdminDashboardComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should show whether the profile-pictures are retrieved from Gravatar', () => {
    // assert
    expect(component.profilePicturesFromGravatarAreEnabled).toBe(true);
    expect(fixture.nativeElement.querySelector('.profile-pictures-from-gravatar input').checked).toBe(true);
  });

  it('should store a change of the retrieval of profile-pictures from Gravatar in the backend', () => {
    // act
    component.onProfilePicturesFromGravatarAreEnabledChanged(false);

    // assert
    expect(component.profilePicturesFromGravatarAreEnabled).toBe(false);
    expect(profilePictureServiceMock.aPIV3ProfilePictureControllerSetProfilePicturesFromGravatarAreEnabledPut).toHaveBeenCalledExactlyOnceWith('accesstoken1', false);
  });
});

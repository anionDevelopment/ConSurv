import { ComponentFixture, TestBed } from '@angular/core/testing';
import { CameraComponent } from './camera.component';
import { UserDataService } from '../../../services/user-data.service';
import { ActivatedRoute, Router } from '@angular/router';
import { of } from 'rxjs';
import { CameraService, StreamingService, UserService } from '../../../generated/con-surv-backend';
import { Component, ChangeDetectionStrategy } from '@angular/core';
import { StorageService } from '../../../services/storage.service';

@Component({
  selector: 'app-user-area-container',
  standalone: false,
  changeDetection: ChangeDetectionStrategy.Eager,
  template: '<ng-content></ng-content>'
})
class MockUserAreaContainerComponent { }
describe('CameraComponent', () => {
  let component: CameraComponent;
  let fixture: ComponentFixture<CameraComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [
        MockUserAreaContainerComponent,
      ],
      imports: [
      ],
      providers: [
        {
          provide: ActivatedRoute,
          useValue: {
            queryParams: of({
              "cameraId": "1"
            }),
          },
        },
        {
          provide: CameraService,
          useValue: {
            aPIV3CameraControllerCameraCameraIdGet: () => of({
              cameraId: "1",
              name: "camera",
            }),
          }
        },
        {
          provide: StreamingService,
          useValue: {}
        },
        {
          provide: UserDataService,
          useValue: {
            getUserName: () => of("username"),
            getNamesOfUser: () => of({ name: "username" }),
            getUserId: () => of("1"),
            userIsAdmin: () => of(true),
          }
        },
        {
          provide: UserService,
          useValue: {
          }
        },
        {
          provide: Router,
          useValue: {
            url: "user/camera",
          },
        },
        {
          provide: StorageService,
          useValue: {
            getAccessToken: () => "at1",
            hasAccessToken: () => false,
          }
        },
      ],
    }).compileComponents();

    fixture = TestBed.createComponent(CameraComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  afterEach(() => {
    //this destroys the component and therefore disposes the video.js-player created in ngOnInit; without this
    //the player keeps its timers and listeners alive, which makes the vitest-worker crash while it is torn down
    fixture.destroy();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

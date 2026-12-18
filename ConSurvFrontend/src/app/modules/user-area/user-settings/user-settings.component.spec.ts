import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ProfilePictureComponent } from '../profile-picture/profile-picture.component';
import { UserProfilePictureService } from '../../../services/user-profile-picture.service';
import type { Mock } from 'vitest';
import { TimestampComponent } from '../timestamp/timestamp.component';
import { UserPreferencesService, defaultUserPreferences } from '../../../services/user-preferences.service';
import { MatSelectModule } from '@angular/material/select';
import { MatFormFieldModule } from '@angular/material/form-field';

import { UserSettingsComponent } from './user-settings.component';
import { UserSettingComponent } from '../user-setting/user-setting.component';
import { ThemeService } from '../../../services/theme.service';
import { signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatDividerModule } from '@angular/material/divider';
import { MatMenuModule } from '@angular/material/menu';
import { MatTooltipModule } from '@angular/material/tooltip';
import { HomePageModule } from '../../home-page/home-page.module';
import { MatIconModule } from '@angular/material/icon';
import { MatSidenavModule } from '@angular/material/sidenav';
import { MatButtonModule } from '@angular/material/button';
import { MatTabsModule } from '@angular/material/tabs';
import { UserAreaContainerComponent } from '../user-area-container/user-area-container.component';
import { UserService } from '../../../generated/con-surv-backend';
import { RouterTestingModule } from '@angular/router/testing';
import { Router } from '@angular/router';
import { StorageService } from '../../../services/storage.service';
import { of } from 'rxjs';
import { UserIconComponent } from '../user-icon/user-icon.component';
import { UserDisplayNameComponent } from '../user-display-name/user-display-name.component';
import { NgxDarkmodeToggleButtonComponent } from '@aniondev/ngx-darkmode-toggle-button';
import { NgxCultureSelectorComponent } from '@aniondev/ngx-culture-selector';
import { AccessTokensComponent } from '../access-tokens/access-tokens.component';
import { MatTableModule } from '@angular/material/table';
import { MatInputModule } from '@angular/material/input';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { FormsModule } from '@angular/forms';

describe('UserSettingsComponent', () => {
  let component: UserSettingsComponent;
  let fixture: ComponentFixture<UserSettingsComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [
        MatSelectModule,
        MatFormFieldModule,
        CommonModule,
        MatDividerModule,
        MatMenuModule,
        MatTooltipModule,
        HomePageModule,
        MatIconModule,
        MatSidenavModule,
        MatButtonModule,
        MatTabsModule,
        NgxDarkmodeToggleButtonComponent,
        NgxCultureSelectorComponent,
        MatTableModule,
        MatInputModule,
        MatCheckboxModule,
        FormsModule,
      ],
      declarations: [
        TimestampComponent,
        UserIconComponent,
        ProfilePictureComponent,
        UserDisplayNameComponent,
        UserAreaContainerComponent,
        UserSettingComponent,
        UserSettingsComponent,
        AccessTokensComponent,
      ],
      providers: [
        { provide: UserProfilePictureService, useValue: { getProfilePicture: () => of(null) } },
        {
          provide: ThemeService,
          useValue: {
            modeOfUser: signal(null),
            loadModeOfUser: vi.fn(),
            unsetModeOfUser: vi.fn(),
          }
        },
        {
          provide: UserPreferencesService,
          useValue: {
            getPreferences: () => of(defaultUserPreferences),
          }
        },
        {
          provide: StorageService,
          useValue: {
            getAccessToken: () => "at1",
            hasAccessToken: () => false,
          }
        },
        {
          provide: UserService,
          useValue: {
            aPIV3UserControllerGetUserInformationGet: (token: string) => of({
              id: "id1",
              name: "admin",
              isAdmin: true,
            }),
            aPIV3UserControllerGetAccessTokensGet: (token: string) => of([]),
          }
        },
        {
          provide: Router,
          useValue: {
            url: '/user/settings'
          }
        }
      ]
    })
      .compileComponents();

    fixture = TestBed.createComponent(UserSettingsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should store the chosen time-format', () => {
    // arrange
    const userPreferencesService = TestBed.inject(UserPreferencesService) as unknown as { setPreferences: Mock };
    userPreferencesService.setPreferences = vi.fn().mockReturnValue(of(void 0));
    component.preferences = { timeFormat: 'Iso8601', culture: 'de' };

    // act
    component.timeFormatSelected('European');

    // assert
    expect(userPreferencesService.setPreferences).toHaveBeenCalledExactlyOnceWith({ timeFormat: 'European', culture: 'de' });
  });

  it('should store the chosen culture together with the other preferences', () => {
    // arrange
    const userPreferencesService = TestBed.inject(UserPreferencesService) as unknown as { setPreferences: Mock };
    userPreferencesService.setPreferences = vi.fn().mockReturnValue(of(void 0));
    component.preferences = { timeFormat: 'American', culture: null };

    // act
    component.cultureSelected('de');

    // assert
    expect(userPreferencesService.setPreferences).toHaveBeenCalledExactlyOnceWith({ timeFormat: 'American', culture: 'de' });
  });

  it('should show every setting as not set together with its default when the user chose nothing', () => {
    // act
    const defaults: string[] = Array.from((fixture.nativeElement as HTMLElement).querySelectorAll('.setting-default')).map(element => element.textContent?.replace(/\s+/g, ' ').trim() ?? '');

    // assert
    expect(defaults).toEqual(['Not set. Default: System', 'Not set. Default: English', 'Not set. Default: ISO 8601']);
    expect((fixture.nativeElement as HTMLElement).querySelectorAll('.setting-unset').length).toBe(0);
  });

  it('should remove a chosen value when it is unset', () => {
    // arrange
    const userPreferencesService = TestBed.inject(UserPreferencesService) as unknown as { setPreferences: Mock };
    userPreferencesService.setPreferences = vi.fn().mockReturnValue(of(void 0));
    component.preferences = { timeFormat: 'American', culture: null };
    fixture.detectChanges();

    // act: the time-format is the only setting which has a value, so it is the only one which can be unset.
    const unsetButtons: HTMLButtonElement[] = Array.from((fixture.nativeElement as HTMLElement).querySelectorAll('.setting-unset'));
    unsetButtons[0].click();

    // assert
    expect(unsetButtons.length).toBe(1);
    expect(userPreferencesService.setPreferences).toHaveBeenCalledExactlyOnceWith({ timeFormat: null, culture: null });
  });

  it('should remove the color-scheme when it is unset', () => {
    // act
    component.colorSchemeUnset();

    // assert
    expect(TestBed.inject(ThemeService).unsetModeOfUser).toHaveBeenCalledTimes(1);
  });
});

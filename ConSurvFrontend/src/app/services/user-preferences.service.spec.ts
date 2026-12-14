import { TestBed } from '@angular/core/testing';
import { firstValueFrom, of } from 'rxjs';
import type { Mock } from 'vitest';

import { UserPreferences, UserPreferencesService, defaultUserPreferences } from './user-preferences.service';
import { UserService } from '../generated/con-surv-backend';
import { StorageService } from './storage.service';

describe('UserPreferencesService', () => {
  let service: UserPreferencesService;
  let userServiceMock: { aPIV3UserControllerGetUserPreferencesGet: Mock, aPIV3UserControllerSetUserPreferencesPut: Mock };
  let storageServiceMock: { getAccessToken: Mock, hasAccessToken: Mock };

  beforeEach(() => {
    userServiceMock = {
      aPIV3UserControllerGetUserPreferencesGet: vi.fn().mockReturnValue(of({ timeFormat: 'American', culture: 'de' })),
      aPIV3UserControllerSetUserPreferencesPut: vi.fn().mockReturnValue(of(null)),
    };
    storageServiceMock = {
      getAccessToken: vi.fn().mockReturnValue('accesstoken1'),
      hasAccessToken: vi.fn().mockReturnValue(true),
    };
    TestBed.configureTestingModule({
      providers: [
        { provide: UserService, useValue: userServiceMock },
        { provide: StorageService, useValue: storageServiceMock },
      ]
    });
    service = TestBed.inject(UserPreferencesService);
  });

  it('should provide the default-preferences without asking the backend when nobody is logged in', async () => {
    // arrange
    storageServiceMock.hasAccessToken.mockReturnValue(false);

    // act
    const preferences: UserPreferences = await firstValueFrom(service.getPreferences());

    // assert
    expect(preferences).toEqual(defaultUserPreferences);
    expect(userServiceMock.aPIV3UserControllerGetUserPreferencesGet).not.toHaveBeenCalled();
  });

  it('should load the preferences of the logged-in user only once', async () => {
    // arrange
    await firstValueFrom(service.getPreferences());

    // act
    const preferences: UserPreferences = await firstValueFrom(service.getPreferences());

    // assert
    expect(preferences).toEqual({ timeFormat: 'American', culture: 'de' });
    expect(userServiceMock.aPIV3UserControllerGetUserPreferencesGet).toHaveBeenCalledTimes(1);
  });

  it('should treat a time-format which the application does not know as not chosen', async () => {
    // arrange
    userServiceMock.aPIV3UserControllerGetUserPreferencesGet.mockReturnValue(of({ timeFormat: 'Unknown' }));

    // act
    const preferences: UserPreferences = await firstValueFrom(service.getPreferences());

    // assert
    expect(preferences).toEqual({ timeFormat: null, culture: null });
  });

  it('should store changed preferences in the backend and inform the subscribers about them', async () => {
    // arrange
    const receivedPreferences: UserPreferences[] = [];
    service.getPreferences().subscribe(preferences => receivedPreferences.push(preferences));

    // act
    await firstValueFrom(service.setPreferences({ timeFormat: 'European', culture: null }));

    // assert
    expect(userServiceMock.aPIV3UserControllerSetUserPreferencesPut).toHaveBeenCalledExactlyOnceWith('accesstoken1', { timeFormat: 'European', culture: null });
    expect(receivedPreferences[receivedPreferences.length - 1]).toEqual({ timeFormat: 'European', culture: null });
  });

  it('should load the preferences again when another user logged in', async () => {
    // arrange
    await firstValueFrom(service.getPreferences());
    storageServiceMock.getAccessToken.mockReturnValue('accesstoken2');
    userServiceMock.aPIV3UserControllerGetUserPreferencesGet.mockReturnValue(of({ timeFormat: 'European' }));

    // act
    const preferences: UserPreferences = await firstValueFrom(service.getPreferences());

    // assert
    expect(preferences).toEqual({ timeFormat: 'European', culture: null });
    expect(userServiceMock.aPIV3UserControllerGetUserPreferencesGet).toHaveBeenCalledTimes(2);
  });
});

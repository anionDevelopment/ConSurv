import { TestBed } from '@angular/core/testing';

import { UserDataService } from './user-data.service';
import { UserService } from '../generated/con-surv-backend';
import { StorageService } from './storage.service';
import { of } from 'rxjs';

describe('UserDataService', () => {
  let service: UserDataService;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [
      ],
      providers: [
        {
          provide: UserService,
          useValue: {
            aPIV3UserControllerGetUserInformationGet: () => of({ id: 'user1', name: 'alice', givenName: 'Alice', familyName: null, isAdmin: false, isModerator: false }),
          }
        }
      ]
    });
    service = TestBed.inject(UserDataService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should provide the names of the user which the backend returned and forget them when the user is unloaded', () => {
    sessionStorage.clear();
    const storageService: StorageService = TestBed.inject(StorageService);
    storageService.setAccessToken('accesstoken1');

    service.getNamesOfUser().subscribe((namesOfUser) => {
      expect(namesOfUser).toEqual({ name: 'alice', givenName: 'Alice', familyName: null });
    });
    service.unloadUserData();

    expect(storageService.getUserGivenName()).toBeNull();
    expect(storageService.getUserFamilyName()).toBeNull();
    sessionStorage.clear();
  });
});

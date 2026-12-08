import { ThemeService } from './theme.service';
import { Injectable } from '@angular/core';
import { UserInformationDTO, UserService } from '../generated/con-surv-backend';
import { StorageService } from './storage.service';
import { Observable, first, map, mergeMap, of, switchMap, tap } from 'rxjs';
import { NamesOfUser } from '../modules/user-area/user-display-name/user-display-name';

@Injectable({
  providedIn: 'root'
})
export class UserDataService {
  private loaded: boolean = false;

  constructor(private userService: UserService, private storageService: StorageService, private themeService: ThemeService) {
  }

  loadUserData(): Observable<void> {
    return this.ensureLoaded();
  }

  unloadUserData() {
    this.loaded = false;//otherwise the user-data of the next login would never be loaded
    this.storageService.setUserName(null);
    this.storageService.setUserGivenName(null);
    this.storageService.setUserFamilyName(null);
    this.storageService.setUserId(null);
    this.storageService.setAccessToken(null);
    this.storageService.setUserIsAdmin(false);
    this.storageService.setUserIsModerator(false);
    this.themeService.unloadModeOfUser();
  }

  getUserId(): Observable<string> {
    return this.ensureLoaded().pipe(map(() => {
      return this.storageService.getUserId();
    }));
  }

  getUserName(): Observable<string> {
    return this.ensureLoaded().pipe(map(() => {
      return this.storageService.getUserName();
    }));
  }

  /** Returns the names of the logged-in user which its display-name is built from. */
  getNamesOfUser(): Observable<NamesOfUser> {
    return this.ensureLoaded().pipe(map(() => {
      return {
        name: this.storageService.getUserName(),
        givenName: this.storageService.getUserGivenName(),
        familyName: this.storageService.getUserFamilyName(),
      };
    }));
  }

  userIsLoggedIn(): Observable<boolean> {
    if (this.storageService.hasAccessToken()) {
      const result = this.userService.aPIV3UserControllerTokenIsValidGet(this.storageService.getAccessToken());
      return result;
    } else {
      return of(false);
    }
  }

  userIsAdmin(): Observable<boolean> {
    return this.ensureLoaded().pipe(map(() => {
      try {
        return this.storageService.getUserIsAdmin();
      } catch {
        return false;
      }
    }));
  }

  userIsModerator(): Observable<boolean> {
    return this.ensureLoaded().pipe(map(() => {
      try {
        return this.storageService.getUserIsModerator();
      } catch {
        return false;
      }
    }));
  }

  ensureLoaded(): Observable<void> {
    let pipe: Observable<any>;
    if (this.loaded) {
      pipe = of(null);//null is required here because otherwise first() will throw a 'no elements in sequence'-error
    } else {
      pipe = this.userService.aPIV3UserControllerGetUserInformationGet(this.storageService.getAccessToken()).pipe(
        tap((value: UserInformationDTO) => {
          this.storageService.setUserName(value.name);
          this.storageService.setUserGivenName(value.givenName);
          this.storageService.setUserFamilyName(value.familyName);
          this.storageService.setUserId(value.id);
          this.storageService.setUserIsAdmin(value.isAdmin);
          this.storageService.setUserIsModerator(value.isModerator);
          this.loaded = true;
        }
        ));
    }
    return pipe.pipe(first());
  }
}

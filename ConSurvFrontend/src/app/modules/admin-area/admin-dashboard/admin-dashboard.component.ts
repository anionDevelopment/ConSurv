import { Component, ChangeDetectionStrategy } from '@angular/core';
import { ProfilePictureService } from '../../../generated/con-surv-backend';
import { StorageService } from '../../../services/storage.service';

@Component({
  selector: 'app-admin-dashboard',
  standalone: false,
  templateUrl: './admin-dashboard.component.html',
  changeDetection: ChangeDetectionStrategy.Eager,
  styleUrl: './admin-dashboard.component.scss'
})
export class AdminDashboardComponent {
  /** Whether the backend retrieves the profile-pictures of the users from Gravatar. */
  profilePicturesFromGravatarAreEnabled = false;

  constructor(private storageService: StorageService, private profilePictureService: ProfilePictureService) {
    this.profilePictureService.aPIV3ProfilePictureControllerGetProfilePicturesFromGravatarAreEnabledGet(this.storageService.getAccessToken()).subscribe(enabled => {
      this.profilePicturesFromGravatarAreEnabled = enabled;
    });
  }

  onProfilePicturesFromGravatarAreEnabledChanged(enabled: boolean): void {
    this.profilePicturesFromGravatarAreEnabled = enabled;
    this.profilePictureService.aPIV3ProfilePictureControllerSetProfilePicturesFromGravatarAreEnabledPut(this.storageService.getAccessToken(), enabled).subscribe();
  }
}

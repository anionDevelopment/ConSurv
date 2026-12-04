import { Component, ChangeDetectionStrategy } from '@angular/core';
import { ActivatedRoute, Params } from '@angular/router';
import { Observable, combineLatest, iif, of, switchMap } from 'rxjs';
import { UserDataService } from '../../../services/user-data.service';
import { NamesOfUser } from '../user-display-name/user-display-name';

@Component({
  selector: 'app-user-dashboard',
  standalone: false,
  templateUrl: './user-dashboard.component.html',
  changeDetection: ChangeDetectionStrategy.Eager,
  styleUrl: './user-dashboard.component.scss'
})
export class UserDashboardComponent {
  namesOfUser: NamesOfUser | null = null;
  constructor(userDataService: UserDataService) {
    userDataService.getNamesOfUser().subscribe(namesOfUser => {
      this.namesOfUser = namesOfUser;
    });
  }
}

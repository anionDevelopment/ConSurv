import { ChangeDetectionStrategy, Component, Input, OnDestroy, OnInit, ViewChild } from '@angular/core';
import { MatPaginator, MatPaginatorIntl } from '@angular/material/paginator';
import { MatSort } from '@angular/material/sort';
import { MatTableDataSource } from '@angular/material/table';
import { finalize, Observable, Subject, takeUntil } from 'rxjs';
import { CameraService, VideoFileDTO } from '../../../generated/con-surv-backend';
import { StorageService } from '../../../services/storage.service';
import { UserPreferences, UserPreferencesService, defaultUserPreferences } from '../../../services/user-preferences.service';
import { formatDuration } from './duration-format';
import { createPaginatorTexts } from './paginator-texts';

/** A downloaded recording is in the memory already, so this is much more time than the browser needs to take it over. */
const millisecondsUntilADownloadIsReleased: number = 60 * 1000;

/**
 * Shows the recorded videos of a camera as sortable table and lets the user view and download them.
 *
 * The backend accepts the access-token only as header, which a browser does not send when it opens an address on its own. A
 * recording is therefore loaded here and handed to the browser as an object-url.
 */
@Component({
  selector: 'app-camera-recordings',
  standalone: false,
  templateUrl: './camera-recordings.component.html',
  changeDetection: ChangeDetectionStrategy.Eager,
  styleUrl: './camera-recordings.component.scss',
  providers: [{ provide: MatPaginatorIntl, useFactory: createPaginatorTexts }]
})
export class CameraRecordingsComponent implements OnInit, OnDestroy {

  /** The id of the camera whose recordings are shown. */
  @Input({ required: true }) cameraId!: string;

  readonly displayedColumns: string[] = ['timestamp', 'filename', 'duration', 'actions'];

  protected readonly formatDuration = formatDuration;

  readonly recordings: MatTableDataSource<VideoFileDTO> = new MatTableDataSource<VideoFileDTO>([]);

  recordingsAreLoaded: boolean = false;

  /** The preferences of the user, which define how the timestamps are shown. */
  preferences: UserPreferences = defaultUserPreferences;

  /* The table does not exist until there are recordings, so these two are set as soon as they are available. */
  @ViewChild(MatSort) set sort(sort: MatSort | undefined) {
    this.recordings.sort = sort ?? null;
  }
  @ViewChild(MatPaginator) set paginator(paginator: MatPaginator | undefined) {
    this.recordings.paginator = paginator ?? null;
  }

  private readonly filenamesBeingLoaded: Set<string> = new Set<string>();
  private viewedRecordings: { tab: Window, url: string }[] = [];
  private readonly destroy$: Subject<void> = new Subject<void>();

  constructor(private cameraService: CameraService, private storageService: StorageService, private userPreferencesService: UserPreferencesService) {
    this.recordings.sortingDataAccessor = getSortValue;
  }

  ngOnInit(): void {
    this.userPreferencesService.getPreferences().pipe(takeUntil(this.destroy$)).subscribe(preferences => this.preferences = preferences);
    this.cameraService.aPIV3CameraControllerListVideosOfCameraCameraIdGet(this.cameraId, this.storageService.getAccessToken()).pipe(takeUntil(this.destroy$)).subscribe((recordings: VideoFileDTO[]) => {
      this.recordings.data = recordings;
      this.recordingsAreLoaded = true;
    });
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
    this.releaseRecordingsOfClosedTabs();
  }

  isBeingLoaded(recording: VideoFileDTO): boolean {
    return this.filenamesBeingLoaded.has(recording.filename!);
  }

  /** Opens the recording itself (not a page which contains it) in a new tab, where the player of the browser plays it. */
  viewRecording(recording: VideoFileDTO): void {
    this.releaseRecordingsOfClosedTabs();
    //the tab has to be opened directly by the click, because the browser blocks a tab which is opened after the loading.
    const tab: Window | null = window.open('', '_blank');
    if (tab === null) {
      return;
    }
    let isOpened: boolean = false;
    this.loadRecording(recording).pipe(
      //without this an empty tab would remain if the loading fails or if the page is left in the meantime.
      finalize(() => {
        if (!isOpened) {
          tab.close();
        }
      })
    ).subscribe((content: Blob) => {
      const url: string = URL.createObjectURL(content);
      this.viewedRecordings.push({ tab, url });
      tab.location.href = url;
      isOpened = true;
    });
  }

  downloadRecording(recording: VideoFileDTO): void {
    this.loadRecording(recording).subscribe((content: Blob) => {
      const url: string = URL.createObjectURL(content);
      const link: HTMLAnchorElement = document.createElement('a');
      link.href = url;
      link.download = recording.filename!;
      link.click();
      //the browser starts the download after the click was handled, and not every browser can finish it when the url is released before.
      setTimeout(() => URL.revokeObjectURL(url), millisecondsUntilADownloadIsReleased);
    });
  }

  private loadRecording(recording: VideoFileDTO): Observable<Blob> {
    const filename: string = recording.filename!;
    this.filenamesBeingLoaded.add(filename);
    //the type has to be requested explicitly: the client prefers json when an action can answer with it, which is the case for its errors, and would then read the video as json.
    return this.cameraService.aPIV3CameraControllerDownloadVideoCameraIdFilenameGet(this.cameraId, filename, this.storageService.getAccessToken(), 'body', false, { httpHeaderAccept: 'video/mp4' }).pipe(
      takeUntil(this.destroy$),
      finalize(() => this.filenamesBeingLoaded.delete(filename))
    );
  }

  /** Releases the memory of the recordings whose tab was closed. A recording whose tab is still open is needed there, for example for seeking. */
  private releaseRecordingsOfClosedTabs(): void {
    this.viewedRecordings.filter(recording => recording.tab.closed).forEach(recording => URL.revokeObjectURL(recording.url));
    this.viewedRecordings = this.viewedRecordings.filter(recording => !recording.tab.closed);
  }
}

/** Returns the value by which a recording is sorted in the given column. The timestamps are compared as points in time and not as texts. */
function getSortValue(recording: VideoFileDTO, column: string): string | number {
  switch (column) {
    case 'timestamp': return new Date(recording.timestamp!).getTime();
    //an unknown duration is treated as the shortest one.
    case 'duration': return recording.durationInSeconds ?? -1;
    default: return recording.filename!;
  }
}

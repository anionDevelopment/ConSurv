import { ComponentFixture, TestBed } from '@angular/core/testing';
import { CommonModule } from '@angular/common';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatPaginatorModule } from '@angular/material/paginator';
import { MatSortModule } from '@angular/material/sort';
import { MatTableModule } from '@angular/material/table';
import { MatTooltipModule } from '@angular/material/tooltip';
import { of, Subject } from 'rxjs';
import type { Mock } from 'vitest';
import { CameraService, VideoFileDTO } from '../../../generated/con-surv-backend';
import { StorageService } from '../../../services/storage.service';
import { UserPreferencesService, defaultUserPreferences } from '../../../services/user-preferences.service';
import { TimestampComponent } from '../timestamp/timestamp.component';
import { CameraRecordingsComponent } from './camera-recordings.component';

describe('CameraRecordingsComponent', () => {
  let fixture: ComponentFixture<CameraRecordingsComponent>;
  let cameraService: {
    aPIV3CameraControllerListVideosOfCameraCameraIdGet: Mock,
    aPIV3CameraControllerDownloadVideoCameraIdFilenameGet: Mock,
  };
  let content: Subject<Blob>;

  /* The order of the names differs from the order of the timestamps, and the texts of the first two timestamps are in another order than the points in time. */
  const recordings: VideoFileDTO[] = [
    { filename: 'b.mp4', timestamp: '2026-12-01T10:00:00+00:00', durationInSeconds: 600 },
    { filename: 'c.mp4', timestamp: '2026-12-01T10:00:00.5+00:00', durationInSeconds: null },
    { filename: 'a.mp4', timestamp: '2026-12-02T10:00:00+00:00', durationInSeconds: 90 },
  ];

  async function create(recordingsOfCamera: VideoFileDTO[]): Promise<void> {
    content = new Subject<Blob>();
    cameraService = {
      aPIV3CameraControllerListVideosOfCameraCameraIdGet: vi.fn().mockReturnValue(of(recordingsOfCamera)),
      aPIV3CameraControllerDownloadVideoCameraIdFilenameGet: vi.fn().mockReturnValue(content),
    };
    await TestBed.configureTestingModule({
      imports: [CommonModule, MatButtonModule, MatIconModule, MatPaginatorModule, MatSortModule, MatTableModule, MatTooltipModule],
      declarations: [CameraRecordingsComponent, TimestampComponent],
      providers: [
        { provide: CameraService, useValue: cameraService },
        { provide: StorageService, useValue: { getAccessToken: () => 'at1' } },
        { provide: UserPreferencesService, useValue: { getPreferences: () => of(defaultUserPreferences) } },
      ]
    }).compileComponents();
    fixture = TestBed.createComponent(CameraRecordingsComponent);
    fixture.componentRef.setInput('cameraId', 'camera1');
    fixture.detectChanges();
    fixture.detectChanges();
  }

  function shownFilenames(): string[] {
    return [...fixture.nativeElement.querySelectorAll('td.mat-column-filename')].map(cell => cell.textContent.trim());
  }

  function click(selector: string): void {
    fixture.nativeElement.querySelector(selector).click();
    fixture.detectChanges();
  }

  beforeEach(() => {
    URL.createObjectURL = vi.fn().mockReturnValue('blob:recording');
    URL.revokeObjectURL = vi.fn();
  });

  afterEach(() => {
    vi.useRealTimers();
    vi.restoreAllMocks();
  });

  it('should show the recordings of the camera, the newest one first', async () => {
    await create(recordings);

    expect(cameraService.aPIV3CameraControllerListVideosOfCameraCameraIdGet).toHaveBeenCalledExactlyOnceWith('camera1', 'at1');
    expect(shownFilenames()).toEqual(['a.mp4', 'c.mp4', 'b.mp4']);
    expect([...fixture.nativeElement.querySelectorAll('td.mat-column-duration')].map(cell => cell.textContent.trim())).toEqual(['0:01:30', '', '0:10:00']);
  });

  it('should sort ascending and descending by the clicked column', async () => {
    await create(recordings);

    click('th.mat-column-timestamp .mat-sort-header-container');
    expect(shownFilenames()).toEqual(['b.mp4', 'c.mp4', 'a.mp4']);
    click('th.mat-column-filename .mat-sort-header-container');
    expect(shownFilenames()).toEqual(['a.mp4', 'b.mp4', 'c.mp4']);
    click('th.mat-column-filename .mat-sort-header-container');
    expect(shownFilenames()).toEqual(['c.mp4', 'b.mp4', 'a.mp4']);
    click('th.mat-column-duration .mat-sort-header-container');
    expect(shownFilenames()).toEqual(['c.mp4', 'a.mp4', 'b.mp4']);
    click('th.mat-column-duration .mat-sort-header-container');
    expect(shownFilenames()).toEqual(['b.mp4', 'a.mp4', 'c.mp4']);
  });

  it('should sort all recordings and not only the ones of the shown page', async () => {
    const manyRecordings: VideoFileDTO[] = Array.from({ length: 60 }, (_, index) => ({ filename: `${index}.mp4`, timestamp: new Date(Date.UTC(2026, 11, 1, 0, index)).toISOString() }));
    await create(manyRecordings);

    expect(shownFilenames().length).toBe(25);
    expect(shownFilenames()[0]).toBe('59.mp4');
  });

  it('should tell when there are no recordings', async () => {
    await create([]);

    expect(fixture.nativeElement.querySelector('.no-recordings')).not.toBeNull();
    expect(fixture.nativeElement.querySelector('table')).toBeNull();
  });

  it('should open the recording itself in a new tab', async () => {
    const tab = { location: { href: '' }, close: vi.fn(), closed: false };
    const open = vi.spyOn(window, 'open').mockReturnValue(tab as unknown as Window);
    await create(recordings);

    click('.view-recording');
    //the tab is opened before the recording is loaded, otherwise the browser would block it.
    expect(open).toHaveBeenCalledExactlyOnceWith('', '_blank');
    expect(cameraService.aPIV3CameraControllerDownloadVideoCameraIdFilenameGet).toHaveBeenCalledExactlyOnceWith('camera1', 'a.mp4', 'at1', 'body', false, { httpHeaderAccept: 'video/mp4' });
    expect(fixture.nativeElement.querySelector('.view-recording').disabled).toBe(true);
    content.next(new Blob());
    content.complete();
    fixture.detectChanges();

    expect(tab.location.href).toBe('blob:recording');
    expect(tab.close).not.toHaveBeenCalled();
    expect(fixture.nativeElement.querySelector('.view-recording').disabled).toBe(false);
    fixture.destroy();
    expect(URL.revokeObjectURL).not.toHaveBeenCalled();
  });

  it('should release a viewed recording after its tab was closed', async () => {
    const tab = { location: { href: '' }, close: vi.fn(), closed: false };
    vi.spyOn(window, 'open').mockReturnValue(tab as unknown as Window);
    await create(recordings);

    click('.view-recording');
    content.next(new Blob());
    content.complete();
    tab.closed = true;
    fixture.destroy();

    expect(URL.revokeObjectURL).toHaveBeenCalledExactlyOnceWith('blob:recording');
  });

  it('should close the empty tab when the page is left before the recording is loaded', async () => {
    const tab = { location: { href: '' }, close: vi.fn(), closed: false };
    vi.spyOn(window, 'open').mockReturnValue(tab as unknown as Window);
    await create(recordings);

    click('.view-recording');
    fixture.destroy();

    expect(tab.close).toHaveBeenCalledOnce();
  });

  it('should download the recording with its filename', async () => {
    let downloadedFilename: string = '';
    vi.spyOn(HTMLAnchorElement.prototype, 'click').mockImplementation(function (this: HTMLAnchorElement) {
      downloadedFilename = this.download;
    });
    await create(recordings);

    vi.useFakeTimers();
    click('.download-recording');
    content.next(new Blob());
    content.complete();

    expect(downloadedFilename).toBe('a.mp4');
    expect(URL.revokeObjectURL).not.toHaveBeenCalled();
    vi.runAllTimers();
    expect(URL.revokeObjectURL).toHaveBeenCalledExactlyOnceWith('blob:recording');
  });

  it('should request the recording as binary data with the generated client', async () => {
    await TestBed.configureTestingModule({
      imports: [CommonModule, MatButtonModule, MatIconModule, MatPaginatorModule, MatSortModule, MatTableModule, MatTooltipModule],
      declarations: [CameraRecordingsComponent, TimestampComponent],
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        { provide: StorageService, useValue: { getAccessToken: () => 'at1' } },
        { provide: UserPreferencesService, useValue: { getPreferences: () => of(defaultUserPreferences) } },
      ]
    }).compileComponents();
    vi.spyOn(HTMLAnchorElement.prototype, 'click').mockImplementation(() => undefined);
    const backend: HttpTestingController = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(CameraRecordingsComponent);
    fixture.componentRef.setInput('cameraId', 'camera1');
    fixture.detectChanges();
    backend.expectOne(request => request.url.endsWith('/ListVideosOfCamera/camera1')).flush(recordings);
    fixture.detectChanges();

    click('.download-recording');
    const request = backend.expectOne(request => request.url.endsWith('/DownloadVideo/camera1/a.mp4')).request;

    expect(request.responseType).toBe('blob');
    expect(request.headers.get('Accept')).toBe('video/mp4');
    expect(request.headers.get('X-AccessToken')).toBe('at1');
  });
});

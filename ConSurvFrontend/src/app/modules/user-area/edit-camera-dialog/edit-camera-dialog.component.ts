import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { MatDialogRef } from '@angular/material/dialog';
import { MAT_DIALOG_DATA } from '@angular/material/dialog';
import { FormControl, FormGroup } from '@angular/forms';
import { StorageService } from '../../../services/storage.service';
import { BehaviorSubject, Observable, Subject, switchMap } from 'rxjs';
import { CameraDTO, CameraService, RecordModeDTO, UpdateCameraDTO } from '../../../generated/con-surv-backend';

@Component({
  selector: 'app-edit-camera-dialog',
  standalone: false,
  templateUrl: './edit-camera-dialog.component.html',
  changeDetection: ChangeDetectionStrategy.Eager,
  styleUrl: './edit-camera-dialog.component.scss'
})
export class EditCameraDialogComponent {

  private cameraData: CameraDTO;
  form: FormGroup;
  nameFormControl: FormControl<string>;
  rtspstreamurlFormControl: FormControl<string>;
  supportsPTZViaONVIFFormControl: FormControl<boolean>;
  onvifUrlFormControl: FormControl<string | null>;
  onvifUsernameFormControl: FormControl<string | null>;
  onvifPasswordFormControl: FormControl<string | null>;
  recordmodeFormControl: FormControl<RecordModeDTO>;
  recordmodeSelectFormControl: FormControl<string>;
  recordmode$: BehaviorSubject<RecordModeDTO>;

  constructor(private dialogRef: MatDialogRef<EditCameraDialogComponent>, private cameraService: CameraService, private storageService: StorageService) {
    const data: any = inject<CameraDTO>(MAT_DIALOG_DATA);
    this.cameraData = data.camera;
    this.nameFormControl = new FormControl<any>(this.cameraData.name!);
    // The server never sends the stream-URL, the ONVIF-URL and the ONVIF-password. These fields start empty and an empty field keeps the stored value.
    this.rtspstreamurlFormControl = new FormControl<any>('');
    this.supportsPTZViaONVIFFormControl = new FormControl<any>(this.cameraData.videoInformationDTO!.supportsPTZViaONVIF!);
    this.onvifUrlFormControl = new FormControl<any>('');
    this.onvifUsernameFormControl = new FormControl<any>(this.cameraData.videoInformationDTO!.onvifUsername ?? null);
    this.onvifPasswordFormControl = new FormControl<any>('');
    this.recordmodeFormControl = new FormControl<any>(this.cameraData.recordModeDTO!);
    this.recordmodeSelectFormControl = new FormControl<any>(this.cameraData.recordModeDTO!.recordMode);
    this.form = new FormGroup({
      name: this.nameFormControl,
      rtspstreamurl: this.rtspstreamurlFormControl,
      supportsPTZViaONVIF: this.supportsPTZViaONVIFFormControl,
      onvifUrl: this.onvifUrlFormControl,
      onvifUsername: this.onvifUsernameFormControl,
      onvifPassword: this.onvifPasswordFormControl,
      recordmode: this.recordmodeFormControl,
      recordmodeselect: this.recordmodeSelectFormControl,
    });
    this.recordmode$ = new BehaviorSubject<RecordModeDTO>(this.cameraData.recordModeDTO!);
    this.recordmodeSelectFormControl.valueChanges.subscribe((newRecordMode: string) => this.recordmodeFormControl.setValue({
      recordMode: newRecordMode
    }));
    this.recordmodeFormControl.valueChanges.subscribe((newValue: RecordModeDTO) => this.recordmode$.next(newValue));
  }

  save() {
    const updated: UpdateCameraDTO = {
      cameraId: this.cameraData.cameraId,
      name: this.form.get('name')!.value,
      recordModeDTO: this.form.get('recordmode')!.value,
      videoInformationDTO: {
        streamURL: this.valueOrNull('rtspstreamurl'),
        supportsPTZViaONVIF: this.form.get('supportsPTZViaONVIF')!.value,
        onvifUrl: this.valueOrNull('onvifUrl'),
        onvifUsername: this.form.get('onvifUsername')!.value,
        onvifPassword: this.valueOrNull('onvifPassword'),
      },
    };
    this.cameraService.aPIV3CameraControllerUpdateCameraPut(this.storageService.getAccessToken(), updated).pipe(
      switchMap(() => {
        const result: Observable<CameraDTO> = this.cameraService.aPIV3CameraControllerCameraCameraIdGet(updated.cameraId!, this.storageService.getAccessToken());
        return result;
      })
    ).subscribe((cameraDTO: CameraDTO) => {
      this.dialogRef.close(cameraDTO);
    });
  }

  /** An empty field is sent as null, which makes the server keep the stored value (the server does not send these values, so they can not be shown). */
  private valueOrNull(controlName: string): string | null {
    const value: string | null = this.form.get(controlName)!.value;
    return value === null || value === '' ? null : value;
  }

  cancel() {
    this.dialogRef.close();
  }

}

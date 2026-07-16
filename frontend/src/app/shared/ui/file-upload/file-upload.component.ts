import { Component, input, output, signal } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { isAllowedFileType } from '../../validators/file-type.validator';
import { isWithinMaxSize } from '../../validators/file-size.validator';

/** Generic drag/click file picker with client-side type+size pre-validation. Emits the raw
 * File on a valid pick; the caller owns the actual upload HTTP call. */
@Component({
  selector: 'sz-file-upload',
  imports: [MatButtonModule, MatIconModule],
  templateUrl: './file-upload.component.html',
  styleUrl: './file-upload.component.scss',
})
export class FileUploadComponent {
  readonly accept = input('.pdf,.docx');
  readonly allowedExtensions = input(['.pdf', '.docx']);
  readonly maxSizeBytes = input(5 * 1024 * 1024);
  readonly label = input('Upload a file');

  readonly fileSelected = output<File>();

  protected readonly errorMessage = signal<string | null>(null);
  protected readonly isDragOver = signal(false);

  onFileInputChange(event: Event): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];
    if (file) this.validateAndEmit(file);
    input.value = '';
  }

  onDrop(event: DragEvent): void {
    event.preventDefault();
    this.isDragOver.set(false);
    const file = event.dataTransfer?.files?.[0];
    if (file) this.validateAndEmit(file);
  }

  onDragOver(event: DragEvent): void {
    event.preventDefault();
    this.isDragOver.set(true);
  }

  onDragLeave(): void {
    this.isDragOver.set(false);
  }

  private validateAndEmit(file: File): void {
    if (!isAllowedFileType(file, this.allowedExtensions())) {
      this.errorMessage.set(`Unsupported file type. Allowed: ${this.allowedExtensions().join(', ')}`);
      return;
    }
    if (!isWithinMaxSize(file, this.maxSizeBytes())) {
      this.errorMessage.set(`File is too large (max ${Math.round(this.maxSizeBytes() / 1024 / 1024)} MB).`);
      return;
    }
    this.errorMessage.set(null);
    this.fileSelected.emit(file);
  }
}

/** Client-side pre-validation only — the server re-validates extension/size independently
 * (see CandidateService.UploadMyResumeAsync), since client checks are trivially bypassable. */
export function isAllowedFileType(file: File, allowedExtensions: string[]): boolean {
  const extension = file.name.slice(file.name.lastIndexOf('.')).toLowerCase();
  return allowedExtensions.includes(extension);
}

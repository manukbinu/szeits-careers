export function isWithinMaxSize(file: File, maxBytes: number): boolean {
  return file.size <= maxBytes;
}

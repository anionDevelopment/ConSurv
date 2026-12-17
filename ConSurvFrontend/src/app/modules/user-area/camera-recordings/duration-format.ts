/** Formats a duration as hours, minutes and seconds, for example "0:10:00". An unknown duration is shown as an empty text. */
export function formatDuration(durationInSeconds: number | null | undefined): string {
  if (durationInSeconds === null || durationInSeconds === undefined) {
    return '';
  }
  const seconds: number = Math.round(durationInSeconds);
  return `${Math.floor(seconds / 3600)}:${twoDigits(Math.floor(seconds / 60) % 60)}:${twoDigits(seconds % 60)}`;
}

function twoDigits(value: number): string {
  return String(value).padStart(2, '0');
}

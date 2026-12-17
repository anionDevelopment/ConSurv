import { formatDuration } from './duration-format';

describe('formatDuration', () => {
  it('should show hours, minutes and seconds', () => {
    expect(formatDuration(0)).toBe('0:00:00');
    expect(formatDuration(599.7)).toBe('0:10:00');
    expect(formatDuration(3725)).toBe('1:02:05');
    expect(formatDuration(360000)).toBe('100:00:00');
  });

  it('should show nothing for an unknown duration', () => {
    expect(formatDuration(null)).toBe('');
    expect(formatDuration(undefined)).toBe('');
  });
});

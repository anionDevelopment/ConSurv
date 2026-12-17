import { getRangeLabel } from './paginator-texts';

describe('getRangeLabel', () => {
  it('should show which entries are shown', () => {
    expect(getRangeLabel(0, 25, 0)).toBe('0 / 0');
    expect(getRangeLabel(0, 25, 3)).toBe('1 – 3 / 3');
    expect(getRangeLabel(1, 25, 120)).toBe('26 – 50 / 120');
    expect(getRangeLabel(4, 25, 120)).toBe('101 – 120 / 120');
  });
});

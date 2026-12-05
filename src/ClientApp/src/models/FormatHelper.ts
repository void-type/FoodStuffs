export function clamp(value: number, min: number, max: number) {
  return Math.max(min, Math.min(value, max));
}

export function toNumber(value: string | number | undefined | null, defaultValue = 0) {
  const number = Number(value);
  return !Number.isNaN(number)
    ? number
    : defaultValue;
}

export function toInt(value: string | number | undefined | null, defaultValue = 0) {
  return Math.floor(toNumber(value, defaultValue));
}

export function toNumberOrNull(value: string | number | undefined | null) {
  if (value === null || typeof value === 'undefined' || value === '') {
    return null;
  }

  const number = Number(value);
  return !Number.isNaN(number)
    ? number
    : null;
}

// A missing param means the default. Anything other than true/false (such as the "null" written for an All choice) means no filter.
export function toBooleanOrNull(value: unknown, defaultValue: boolean | null = null) {
  if (typeof value === 'undefined') {
    return defaultValue;
  }

  if (value === 'true') {
    return true;
  }

  if (value === 'false') {
    return false;
  }

  return null;
}

export function trimAndTitleCase(value: string) {
  return value
    .trim()
    .split(' ')
    .filter(word => word.length > 0)
    .map(word => (word[0] || '').toUpperCase() + word.substring(1).toLowerCase())
    .join(' ');
}

export function isNil(value: string | null | undefined | object | number) {
  return value === null || typeof value === 'undefined' || value === '';
}

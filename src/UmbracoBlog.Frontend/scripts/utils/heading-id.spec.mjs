import { describe, test, expect } from 'vitest';
import { getHeadingId } from './heading-id.mjs';

describe('getHeadingId', () => {

  test.each([
    ['Test Heading', 'test-heading'],
    ['Another Heading!', 'another-heading'],
    ['Heading With Spaces', 'heading-with-spaces'],
    ['#CoolHeading', 'coolheading']
  ])('should generate an ID based on heading text if no ID exists', (text, expectedId) => {
    const heading = document.createElement('h2');
    heading.textContent = text;
    const id = getHeadingId(heading);
    expect(id).toBe(expectedId);
  });

  test('should return existing ID if present', () => {
    const heading = document.createElement('h2');
    heading.id = 'existing-id';
    const id = getHeadingId(heading);
    expect(id).toBe('existing-id');
  });

});

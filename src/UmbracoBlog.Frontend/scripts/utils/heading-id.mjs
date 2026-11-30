/**
 * Gets the ID for a heading element, generating one if it doesn't exist.
 * @param {HTMLElement} heading - The heading element.
 * @returns {string} The ID of the heading.
 */
export let getHeadingId = function(heading) {
  return heading.id || heading.textContent.toLowerCase().replace(/\s+/g, '-').replace(/[^\w-]/g, '');
};

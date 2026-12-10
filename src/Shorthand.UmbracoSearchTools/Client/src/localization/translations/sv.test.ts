import { describe, expect, it } from "vitest";
import en from "./en.ts";
import sv from "./sv.ts";

type Terms = Record<string, string | ((...args: never[]) => string)>;

describe("Swedish localization", () => {
  it("covers the English keys and takes the same arguments", () => {
    // Arrange
    const english = en.shorthandSearchTools as Terms;
    const swedish = sv.shorthandSearchTools as Terms;

    // Act & Assert
    expect(Object.keys(swedish).sort()).toEqual(Object.keys(english).sort());
    for (const key of Object.keys(english)) {
      expect(typeof swedish[key], key).toBe(typeof english[key]);
      if (typeof english[key] === "function") {
        expect((swedish[key] as () => string).length, key).toBe((english[key] as () => string).length);
      }
    }
  });

  it("puts the arguments into the translated text", () => {
    // Arrange
    const swedish = sv.shorthandSearchTools as Record<string, (...args: unknown[]) => string>;

    // Act
    const headline = swedish.clearCacheSuccessTitle("Umb_Media");
    const message = swedish.clearCacheSuccessMessage(6);

    // Assert
    expect(headline).toContain("Umb_Media");
    expect(message).toContain("6");
  });
});

import { beforeEach, describe, expect, it, vi } from "vitest";
import type { IndexField } from "../api.ts";

const getIndexFields = vi.hoisted(() => vi.fn());

vi.mock("@umbraco-cms/backoffice/external/lit", () => {
  const template = (parts: TemplateStringsArray, ...values: unknown[]) =>
    parts.reduce(
      (result, part, index) =>
        result + part + (Array.isArray(values[index])
          ? values[index].join("")
          : String(values[index] ?? "")),
      "",
    );
  return {
    html: template,
    css: template,
    nothing: "",
    repeat: (items: unknown[], _key: unknown, render: (item: unknown) => string) => items.map(render),
    customElement: () => (target: unknown) => target,
    property: () => () => {},
    state: () => () => {}
  };
});
vi.mock("@umbraco-cms/backoffice/lit-element", () => ({
  UmbLitElement: class {
    localize = {
      term: (key: string, ...args: unknown[]) => (args.length > 0 ? `${key}(${args.join("|")})` : key),
      string: (value: string) => `localized:${value}`
    };
    contextCallback?: (context: unknown) => void;
    consumeContext(_token: unknown, callback: (context: unknown) => void) {
      this.contextCallback = callback;
    }
    // The fake workspace context exposes its unique as a plain value instead of an observable
    observe(source: { value?: unknown } | undefined, callback: (value: unknown) => void) {
      callback(source?.value);
    }
  }
}));
vi.mock("@umbraco-cms/backoffice/resources", () => ({
  tryExecute: async (_host: unknown, promise: Promise<unknown>) => {
    try {
      return await promise;
    } catch (error) {
      return { error };
    }
  }
}));
vi.mock("@umbraco-cms/backoffice/style", () => ({ UmbTextStyles: "" }));
vi.mock("@umbraco-cms/backoffice/workspace", () => ({ UMB_ENTITY_WORKSPACE_CONTEXT: "UMB_ENTITY_WORKSPACE_CONTEXT" }));
vi.mock("../api.ts", () => ({ getIndexFields }));

import ShorthandLuceneFieldsBoxElement from "./lucene-fields-box.element.ts";

type BoxInternals = {
  manifest?: { name?: string; meta?: { label?: string } };
  _filter: string;
  _loading: boolean;
  contextCallback?: (context: unknown) => void;
  render: () => string;
};

function createBox(): BoxInternals {
  return new ShorthandLuceneFieldsBoxElement() as unknown as BoxInternals;
}

/** Hands the box a workspace context for the index and waits for the fields to load. */
async function openIndex(box: BoxInternals, indexAlias: string | undefined) {
  box.contextCallback?.({ unique: { value: indexAlias } });
  await vi.waitFor(() => expect(box._loading).toBe(false));
}

function fields(...names: Array<string>): Array<IndexField> {
  return names.map(name => ({ name, valueType: null }));
}

describe("Lucene fields box", () => {
  beforeEach(() => {
    getIndexFields.mockReset().mockResolvedValue({ data: [] });
  });

  it("loads the fields of the index the workspace shows", async () => {
    // Arrange
    const box = createBox();
    getIndexFields.mockResolvedValue({
      data: [
        { name: "Field_Umb_Level_integers", valueType: "int" },
        { name: "Field_Umb_Id_keywords", valueType: null }
      ]
    });

    // Act
    await openIndex(box, "Umb_Media");
    const output = box.render();

    // Assert
    expect(getIndexFields).toHaveBeenCalledWith("Umb_Media");
    expect(output).toContain("Field_Umb_Level_integers");
    expect(output).toContain("<uui-tag look=\"secondary\">int</uui-tag>");
    expect(output).toContain("Field_Umb_Id_keywords");
    expect(output).toContain("shorthandSearchTools_luceneFieldsCount(2)");
  });

  it("does not load again when the workspace reports the same index", async () => {
    // Arrange
    const box = createBox();
    await openIndex(box, "Umb_Media");

    // Act
    await openIndex(box, "Umb_Media");

    // Assert
    expect(getIndexFields).toHaveBeenCalledTimes(1);
  });

  it("waits for the workspace to know which index it shows", async () => {
    // Arrange
    const box = createBox();

    // Act
    await openIndex(box, undefined);

    // Assert
    expect(getIndexFields).not.toHaveBeenCalled();
  });

  it("filters the fields by name, ignoring case", async () => {
    // Arrange
    const box = createBox();
    getIndexFields.mockResolvedValue({ data: fields("Field_Umb_Tags_keywords", "Field_Umb_Name_textsr1", "__Query_Field_tags_keywords") });
    await openIndex(box, "Umb_PublishedContent");

    // Act
    box._filter = "  TAGS ";
    const output = box.render();

    // Assert
    expect(output).toContain("Field_Umb_Tags_keywords");
    expect(output).toContain("__Query_Field_tags_keywords");
    expect(output).not.toContain("Field_Umb_Name_textsr1");
    expect(output).toContain("shorthandSearchTools_luceneFieldsCount(2)");
  });

  it("says so when no field matches the filter", async () => {
    // Arrange
    const box = createBox();
    getIndexFields.mockResolvedValue({ data: fields("Field_Umb_Id_keywords") });
    await openIndex(box, "Umb_Media");

    // Act
    box._filter = "missing";
    const output = box.render();

    // Assert
    expect(output).toContain("shorthandSearchTools_luceneFieldsNoMatch");
    expect(output).not.toContain("Field_Umb_Id_keywords");
  });

  it("says so when the index has no fields", async () => {
    // Arrange
    const box = createBox();

    // Act
    await openIndex(box, "Umb_Members");
    const output = box.render();

    // Assert
    expect(output).toContain("shorthandSearchTools_luceneFieldsEmpty");
  });

  it("shows an error when the fields cannot be loaded", async () => {
    // Arrange
    const box = createBox();
    getIndexFields.mockRejectedValue(new Error("Not found"));

    // Act
    await openIndex(box, "Umb_Content");
    const output = box.render();

    // Assert
    expect(output).toContain("shorthandSearchTools_luceneFieldsError");
  });

  it("uses the localized label of its manifest as headline", () => {
    // Arrange
    const box = createBox();
    box.manifest = { name: "Lucene Fields Box", meta: { label: "#shorthandSearchTools_luceneFieldsHeadline" } };

    // Act
    const output = box.render();

    // Assert
    expect(output).toContain("headline=localized:#shorthandSearchTools_luceneFieldsHeadline");
  });
});

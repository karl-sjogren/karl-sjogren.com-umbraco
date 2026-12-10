import { UmbLocalizationDictionary } from "@umbraco-cms/backoffice/localization-api";

export default {
  shorthandSearchTools: {
    clearCacheAction: "Töm värdecache",
    clearCacheHeadline: (indexAlias: string) => `Töm värdecachen för ${indexAlias}?`,
    clearCacheContent: "Detta tar bort de cachade indexvärdena för alla objekt i indexet, så att innehållsindexerare och värdehanterare körs igen vid nästa ombyggnad. Indexet behåller sitt nuvarande innehåll tills det byggs om. Andra index som innehåller samma objekt i samma tillstånd delar dessa cachade värden och förlorar dem också.",
    clearCacheConfirm: "Töm cache",
    clearCacheSuccessTitle: (indexAlias: string) => `Värdecachen för ${indexAlias} har tömts`,
    clearCacheSuccessMessage: (itemCount: number) => `Cachade värden togs bort för ${itemCount} objekt. Bygg om indexet för att ändringarna ska slå igenom.`,
    luceneFieldsHeadline: "Lucene-fält",
    luceneFieldsFilter: "Filtrera fält",
    luceneFieldsCount: (count: number) => `${count} fält`,
    luceneFieldsEmpty: "Indexet innehåller inga fält.",
    luceneFieldsNoMatch: "Inga fält matchar filtret.",
    luceneFieldsError: "Kunde inte hämta fälten för indexet.",
    luceneFieldsRefresh: "Uppdatera",
    luceneFieldsCopy: "Kopiera fältnamn"
  }
} as UmbLocalizationDictionary;

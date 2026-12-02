import { UmbLocalizationDictionary } from "@umbraco-cms/backoffice/localization-api";

export default {
  dashboard: {
    welcome_heading: "Välkommen till Karls Umbraco Blog",
    welcome_logged_in_as_prefix: "Jag hoppas att du har en bra dag",
    welcome_logged_in_as_suffix: "!", // This is appended directly after the user's name
    welcome_body_line1: "Detta projekt byggdes för att testa mitt andra projekt \"Umbraco Code First\" men också för att ersätta min åldrande blogg.",
    welcome_body_line2: "Det visar mina experiment och lärdomar med Umbraco Code First och Umbraco i allmänhet.",
    welcome_body_line3: "Om du har klonat detta för att skapa din egen blogg kan du redigera detta innehåll i backoffice-tilläggsprojektet."
  }
} as UmbLocalizationDictionary;

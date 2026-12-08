namespace UmbracoBlog.Umbraco.Features.Search;

public static class Constants {
    public static class Variance {
        public const string Invariant = "none";
    }

    public static class FieldValues {
        public const string Integers = "integers";
        public const string Decimals = "decimals";
        public const string DateTimeOffsets = "datetimeoffsets";
        public const string Keywords = "keywords";
        public const string Texts = "texts";
        public const string TextsR1 = "textsr1";
        public const string TextsR2 = "textsr2";
        public const string TextsR3 = "textsr3";
    }

    public static class SystemFields {
        private const string _prefix = "Sys_";

        public const string Protection = $"{_prefix}Protection";
        public const string Culture = $"{_prefix}Culture";

        public const string AggregatedTexts = $"{_prefix}aggregated_texts";
        public const string AggregatedTextsR1 = $"{_prefix}aggregated_textsr1";
        public const string AggregatedTextsR2 = $"{_prefix}aggregated_textsr2";
        public const string AggregatedTextsR3 = $"{_prefix}aggregated_textsr3";
    }
}

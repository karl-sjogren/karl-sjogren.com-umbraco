using System.Net;
using System.Text.RegularExpressions;
using Umbraco.Cms.Core.Models.Blocks;
using UmbracoBlog.Core.Contracts;
using UmbracoBlog.Core.Elements;

namespace UmbracoBlog.Core.Services;

public partial class ReadingTimeCalculator : IReadingTimeCalculator {
    internal const double WordsPerMinute = 230;
    internal const double SecondsPerCodeLine = 3;
    internal const double SecondsPerDiagram = 20;
    internal const double FirstImageSeconds = 12;
    internal const double MinimumImageSeconds = 3;

    [GeneratedRegex("<[^>]*>", RegexOptions.CultureInvariant)]
    private static partial Regex _htmlTagRegex { get; }

    [GeneratedRegex(@"\S+", RegexOptions.CultureInvariant)]
    private static partial Regex _wordRegex { get; }

    public TimeSpan Calculate(BlockListModel? content) {
        var seconds = CalculateSeconds(content);
        var minutes = Math.Max(1, Math.Ceiling(seconds / 60));

        return TimeSpan.FromMinutes(minutes);
    }

    internal static double CalculateSeconds(BlockListModel? content) {
        if(content is null) {
            return 0;
        }

        var words = 0;
        var codeLines = 0;
        var images = 0;
        var diagrams = 0;

        foreach(var element in content.Select(x => x.Content)) {
            switch(element) {
                case ContentBlock contentBlock:
                    words += CountWords(contentBlock.Content?.ToHtmlString());
                    break;
                case NoticeBlock noticeBlock:
                    words += CountWords(noticeBlock.Text);
                    break;
                case CodeBlock codeBlock:
                    codeLines += CountLines(codeBlock.Code);
                    break;
                case ImageBlock:
                    images++;
                    break;
                case ImageGalleryBlock imageGalleryBlock:
                    var galleryImages = imageGalleryBlock.Images?.Select(x => x.Content).OfType<ImageGalleryImageBlock>() ?? [];
                    foreach(var galleryImage in galleryImages) {
                        images++;
                        words += CountWords(galleryImage.Description);
                    }

                    break;
                case MermaidBlock:
                    diagrams++;
                    break;
            }
        }

        return (words * 60 / WordsPerMinute)
            + (codeLines * SecondsPerCodeLine)
            + GetImageSeconds(images)
            + (diagrams * SecondsPerDiagram);
    }

    internal static int CountWords(string? html) {
        if(string.IsNullOrWhiteSpace(html)) {
            return 0;
        }

        // Tags are replaced with a space so that adjacent block elements don't merge into one word
        var text = WebUtility.HtmlDecode(_htmlTagRegex.Replace(html, " "));
        return _wordRegex.Count(text);
    }

    internal static int CountLines(string? code) {
        if(string.IsNullOrWhiteSpace(code)) {
            return 0;
        }

        return code
            .Split('\n')
            .Count(line => !string.IsNullOrWhiteSpace(line));
    }

    // The first image gets the most attention, later ones are skimmed faster
    internal static double GetImageSeconds(int imageCount) {
        var seconds = 0d;
        for(var i = 0; i < imageCount; i++) {
            seconds += Math.Max(FirstImageSeconds - i, MinimumImageSeconds);
        }

        return seconds;
    }
}

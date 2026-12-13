using Umbraco.Cms.Core.Models.Blocks;

namespace UmbracoBlog.Core.Contracts;

public interface IReadingTimeCalculator {
    /// <summary>
    /// Estimates how long it takes to read the given blocks, weighting text, code, images and diagrams differently.
    /// </summary>
    /// <returns>The estimated reading time rounded up to whole minutes, never less than one minute.</returns>
    TimeSpan Calculate(BlockListModel? content);
}

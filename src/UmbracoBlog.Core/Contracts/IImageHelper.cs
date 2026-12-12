using Umbraco.Cms.Core.Models;

namespace UmbracoBlog.Core.Contracts;

public interface IImageHelper {
    (int width, int height) GetImageDimensions(MediaWithCrops media);
}

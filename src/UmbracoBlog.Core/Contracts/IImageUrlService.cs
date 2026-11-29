namespace UmbracoBlog.Core.Contracts;

public interface IImageUrlService {
    string BuildImageUrl(string baseUrl, string imageFormat, int? width = null, int? height = null, byte? quality = null);
}

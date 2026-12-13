using UmbracoBlog.Core.ViewModels;

namespace UmbracoBlog.Umbraco.Features.BlogPost;

public class BlogPostViewModel : ViewModelBase<Core.Documents.BlogPost> {
    public ICollection<BlogPostSimilarPostViewModel> SimilarPosts { get; }
    public TimeSpan ReadingTime { get; }

    public BlogPostViewModel(Core.Documents.BlogPost content, ICollection<BlogPostSimilarPostViewModel> similarViewModels, TimeSpan readingTime) : base(content) {
        SimilarPosts = similarViewModels;
        ReadingTime = readingTime;
    }
}

public record BlogPostSimilarPostViewModel(string Title, DateTime PublishDate, string Url);

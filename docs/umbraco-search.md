# Umbraco.Cms.Search thoughts

I've spent a few evenings porting some search functionality to Umbraco.Cms.Search and have run into a few thoughts and pain points.

- A lot of async methods lacks cancellation support. Not sure if examine is missing this or not, but if working against for example
  Elasticsearch or another remote service it would be really good to have.
- Backoffice really needs a way to rebuild the database cache, we don't want to deploy code to production just to refresh the cache.
  - This would not just make it easier to do but would also help people understand that the cache exists and needs to be updated
    (a lot of people won't read that far into the documentation).
  - At least the documentation about "The Backoffice -> Rebuilding the index" should mention that it is rebuilt from the cache.
- Lower level extension points for Examine/Lucene.
  - Need some way to add Lucene queries and not just Examine wrappers. Didn't find a way to do this with `AddCustomFilter`.
  - Managed to get around this by implementing a custom Searcher and implementing my own "Search" method and copying a lot of
    internals from the default implementation. See
    <https://github.com/karl-sjogren/karl-sjogren.com-umbraco/blob/develop/src/UmbracoBlog.Umbraco/Features/Search/UmbracoBlogSearcher.cs>..
  - At least making more stuff in ExamineSearcher protected and virtual would make it easier to extend without copying internals.
  - Constants classes are internal, which makes it harder to reuse or reference important values without copying them.
- Backoffice should show the real field names somewhere.
  - I spent a lot of time trying to understand why my queries weren't matching anything.
  - In the end I found that I needed `FieldNameHelper.FieldName("UmbracoBlog_ContentTypeAlias", "keywords")`, but I'm still not sure
    why that "keywords" thing is necessary or what other values might be used.

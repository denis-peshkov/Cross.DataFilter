namespace Cross.DataFilter.Pagination.Helpers;

internal static class PagingHelper
{
    /// <summary>
    /// Skip count for a 1-based page. Returns false when the offset does not fit in
    /// <see cref="int"/>, because <c>Skip</c> cannot represent a larger jump.
    /// </summary>
    public static bool TryGetSkipCount(int page, int pageSize, out int skipCount)
    {
        // Multiply in long so a large page/pageSize cannot wrap the offset to 0 or a negative Skip.
        var offset = ((long)page - 1) * pageSize;
        if (offset > int.MaxValue)
        {
            skipCount = 0;
            return false;
        }

        skipCount = (int)offset;
        return true;
    }
}

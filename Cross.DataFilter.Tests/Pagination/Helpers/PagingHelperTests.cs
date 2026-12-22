namespace Cross.DataFilter.Tests.Pagination.Helpers;

[TestFixture]
public class PagingHelperTests
{
    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenFirstPage_WhenTryGetSkipCount_ThenSkipIsZero()
    {
        // Act
        var fitsInSkip = PagingHelper.TryGetSkipCount(page: 1, pageSize: 20, out var skipCount);

        // Assert
        Assert.That(fitsInSkip, Is.True);
        Assert.That(skipCount, Is.EqualTo(0));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenSecondPage_WhenTryGetSkipCount_ThenSkipIsPageSize()
    {
        // Act
        var fitsInSkip = PagingHelper.TryGetSkipCount(page: 2, pageSize: 20, out var skipCount);

        // Assert
        Assert.That(fitsInSkip, Is.True);
        Assert.That(skipCount, Is.EqualTo(20));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenOffsetEqualToIntMaxValue_WhenTryGetSkipCount_ThenSkipFits()
    {
        // Act
        var fitsInSkip = PagingHelper.TryGetSkipCount(page: 2, pageSize: int.MaxValue, out var skipCount);

        // Assert
        Assert.That(fitsInSkip, Is.True);
        Assert.That(skipCount, Is.EqualTo(int.MaxValue));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenOffsetAboveIntMaxValue_WhenTryGetSkipCount_ThenSkipDoesNotFit()
    {
        // Act
        var fitsInSkip = PagingHelper.TryGetSkipCount(page: 65537, pageSize: 65536, out var skipCount);

        // Assert
        Assert.That(fitsInSkip, Is.False);
        Assert.That(skipCount, Is.EqualTo(0));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenMaxPageSizeOnLaterPage_WhenTryGetSkipCount_ThenSkipDoesNotFit()
    {
        // Act
        var fitsInSkip = PagingHelper.TryGetSkipCount(page: 3, pageSize: int.MaxValue, out var skipCount);

        // Assert
        Assert.That(fitsInSkip, Is.False);
        Assert.That(skipCount, Is.EqualTo(0));
    }
}

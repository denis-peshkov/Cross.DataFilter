namespace Cross.DataFilter.CQRS.Tests.Handlers;

[TestFixture]
public class PaginationValidatorTests
{
    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenNullPageAndPageSize_WhenValidatePaginatedQuery_ThenSucceeds()
    {
        // Arrange
        var validator = new PaginatedQueryValidator();
        var query = new TestEntityPaginationQuery(null, null, null, null);

        // Act
        var result = validator.Validate(query);

        // Assert
        Assert.That(result.IsValid, Is.True);
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenPageWithoutPageSize_WhenValidatePaginatedQuery_ThenFails()
    {
        // Arrange
        var validator = new PaginatedQueryValidator();
        var query = new TestEntityPaginationQuery(1, null, null, null);

        // Act
        var result = validator.Validate(query);

        // Assert
        Assert.That(result.IsValid, Is.False);
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenPageSizeWithoutPage_WhenValidatePaginatedQuery_ThenFails()
    {
        // Arrange
        var validator = new PaginatedQueryValidator();
        var query = new TestEntityPaginationQuery(null, 20, null, null);

        // Act
        var result = validator.Validate(query);

        // Assert
        Assert.That(result.IsValid, Is.False);
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenZeroPage_WhenValidatePaginatedQuery_ThenFails()
    {
        // Arrange
        var validator = new PaginatedQueryValidator();
        var query = new TestEntityPaginationQuery(0, 20, null, null);

        // Act
        var result = validator.Validate(query);

        // Assert
        Assert.That(result.IsValid, Is.False);
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenZeroPageSize_WhenValidatePaginatedQuery_ThenFails()
    {
        // Arrange
        var validator = new PaginatedQueryValidator();
        var query = new TestEntityPaginationQuery(1, 0, null, null);

        // Act
        var result = validator.Validate(query);

        // Assert
        Assert.That(result.IsValid, Is.False);
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenValidPageAndPageSize_WhenValidatePaginatedQuery_ThenSucceeds()
    {
        // Arrange
        var validator = new PaginatedQueryValidator();
        var query = new TestEntityPaginationQuery(1, 20, null, null);

        // Act
        var result = validator.Validate(query);

        // Assert
        Assert.That(result.IsValid, Is.True);
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenNullPageSize_WhenValidateAutoCompleteQuery_ThenSucceeds()
    {
        // Arrange
        var validator = new AutoCompleteQueryValidator();
        var query = new TestEntityAutoCompleteQuery(null, null, null, new TestEntityFilter());

        // Act
        var result = validator.Validate(query);

        // Assert
        Assert.That(result.IsValid, Is.True);
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenPageSizeWithoutPage_WhenValidateAutoCompleteQuery_ThenFails()
    {
        // Arrange
        var validator = new AutoCompleteQueryValidator();
        var query = new TestEntityAutoCompleteQuery(null, 10, null, new TestEntityFilter());

        // Act
        var result = validator.Validate(query);

        // Assert
        Assert.That(result.IsValid, Is.False);
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenZeroPage_WhenValidateAutoCompleteQuery_ThenFails()
    {
        // Arrange
        var validator = new AutoCompleteQueryValidator();
        var query = new TestEntityAutoCompleteQuery(0, 10, null, new TestEntityFilter());

        // Act
        var result = validator.Validate(query);

        // Assert
        Assert.That(result.IsValid, Is.False);
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenPageSizeAboveLimit_WhenValidateAutoCompleteQuery_ThenFails()
    {
        // Arrange
        var validator = new AutoCompleteQueryValidator();
        var query = new TestEntityAutoCompleteQuery(1, 501, null, new TestEntityFilter());

        // Act
        var result = validator.Validate(query);

        // Assert
        Assert.That(result.IsValid, Is.False);
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenValidPaging_WhenValidateAutoCompleteQuery_ThenSucceeds()
    {
        // Arrange
        var validator = new AutoCompleteQueryValidator();
        var query = new TestEntityAutoCompleteQuery(1, 500, null, new TestEntityFilter());

        // Act
        var result = validator.Validate(query);

        // Assert
        Assert.That(result.IsValid, Is.True);
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenPageWithoutPageSize_WhenValidatePaginatedQueryOfT_ThenFails()
    {
        // Arrange
        var validator = new PaginatedQueryValidator<TestEntityPaginationQuery>();
        var query = new TestEntityPaginationQuery(1, null, null, null);

        // Act
        var result = validator.Validate(query);

        // Assert
        Assert.That(result.IsValid, Is.False);
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenValidPageAndPageSize_WhenValidatePaginatedQueryOfT_ThenSucceeds()
    {
        // Arrange
        var validator = new PaginatedQueryValidator<TestEntityPaginationQuery>();
        var query = new TestEntityPaginationQuery(1, 20, null, null);

        // Act
        var result = validator.Validate(query);

        // Assert
        Assert.That(result.IsValid, Is.True);
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenPageSizeWithoutPage_WhenValidateAutoCompleteQueryOfT_ThenFails()
    {
        // Arrange
        var validator = new AutoCompleteQueryValidator<TestEntityAutoCompleteQuery>();
        var query = new TestEntityAutoCompleteQuery(null, 10, null, new TestEntityFilter());

        // Act
        var result = validator.Validate(query);

        // Assert
        Assert.That(result.IsValid, Is.False);
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenValidPaging_WhenValidateAutoCompleteQueryOfT_ThenSucceeds()
    {
        // Arrange
        var validator = new AutoCompleteQueryValidator<TestEntityAutoCompleteQuery>();
        var query = new TestEntityAutoCompleteQuery(1, 500, null, new TestEntityFilter());

        // Act
        var result = validator.Validate(query);

        // Assert
        Assert.That(result.IsValid, Is.True);
    }
}

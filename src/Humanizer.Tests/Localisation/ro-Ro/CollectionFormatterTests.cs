namespace roRO;

/// <summary>
/// Contains unit tests for the <see cref="CollectionFormatter"/> class.
/// </summary>
[UseCulture("ro-RO")]
public class CollectionFormatterTests
{
    /// <summary>
    /// Tests the humanization of a collection with one item.
    /// </summary>
    [Fact]
    public void OneItem()
    {
        var collection = new List<int>([1]);
        var humanized = "1";
        Assert.Equal(humanized, collection.Humanize());
    }

    /// <summary>
    /// Tests the humanization of a collection with two items.
    /// </summary>
    [Fact]
    public void TwoItems()
    {
        var collection = new List<int>([1, 2]);
        var humanized = "1 și 2";
        Assert.Equal(humanized, collection.Humanize());
    }

    /// <summary>
    /// Tests the humanization of a collection with more than two items.
    /// </summary>
    [Fact]
    public void MoreThanTwoItems()
    {
        var collection = new List<int>([1, 2, 3]);
        var humanized = "1, 2 și 3";
        Assert.Equal(humanized, collection.Humanize());
    }
}
public class SomeClass
{
    /// <summary>
    /// Gets or sets a string value.
    /// </summary>
    public string? SomeString;

    /// <summary>
    /// Gets or sets an integer value.
    /// </summary>
    public int SomeInt;

    /// <summary>
    /// Returns a string that represents the current object.
    /// </summary>
    /// <returns>A string that represents the current object.</returns>
    public override string ToString() =>
        "ToString";
}

[UseCulture("en")]
/// <summary>
/// Tests for the Humanize functionality of collections.
/// </summary>
public class CollectionHumanizeTests
{
    /// <summary>
    /// Tests that Humanize returns only the name when the collection contains one item.
    /// </summary>
    [Fact]
    public void HumanizeReturnsOnlyNameWhenCollectionContainsOneItem()
    {
        var collection = new List<string> { "A String" };

        Assert.Equal("A String", collection.Humanize());
    }

    /// <summary>
    /// Tests that Humanize uses the specified separator when more than one item is in the collection.
    /// </summary>
    [Fact]
    public void HumanizeUsesSeparatorWhenMoreThanOneItemIsInCollection()
    {
        var collection = new List<string>
        {
            "A String",
            "Another String",
        };

        Assert.Equal("A String or Another String", collection.Humanize("or"));
    }

    /// <summary>
    /// Tests that Humanize defaults the separator to "and".
    /// </summary>
    [Fact]
    public void HumanizeDefaultsSeparatorToAnd()
    {
        var collection = new List<string>
        {
            "A String",
            "Another String",
        };

        Assert.Equal("A String and Another String", collection.Humanize());
    }

    /// <summary>
    /// Tests that Humanize uses the Oxford comma.
    /// </summary>
    [Fact]
    public void HumanizeUsesOxfordComma()
    {
        var collection = new List<string>
        {
            "A String",
            "Another String",
            "A Third String",
        };

        Assert.Equal("A String, Another String, or A Third String", collection.Humanize("or"));
    }

    /// <summary>
    /// A collection of test objects.
    /// </summary>
    readonly List<SomeClass> testCollection =
    [
        new() { SomeInt = 1, SomeString = "One" },
        new() { SomeInt = 2, SomeString = "Two" },
        new() { SomeInt = 3, SomeString = "Three" }
    ];

    /// <summary>
    /// Tests that Humanize defaults to calling ToString on the objects in the collection.
    /// </summary>
    [Fact]
    public void HumanizeDefaultsToToString() =>
        Assert.Equal("ToString, ToString, or ToString", testCollection.Humanize("or"));

    /// <summary>
    /// Tests that Humanize uses the string display formatter.
    /// </summary>
    [Fact]
    public void HumanizeUsesStringDisplayFormatter()
    {
        var humanized = testCollection.Humanize(sc => $"SomeObject #{sc.SomeInt} - {sc.SomeString}");
        Assert.Equal("SomeObject #1 - One, SomeObject #2 - Two, and SomeObject #3 - Three", humanized);
    }

    /// <summary>
    /// Tests that Humanize uses the object display formatter.
    /// </summary>
    [Fact]
    public void HumanizeUsesObjectDisplayFormatter()
    {
        var humanized = testCollection.Humanize(sc => sc.SomeInt);
        Assert.Equal("1, 2, and 3", humanized);
    }

    /// <summary>
    /// Tests that Humanize uses the string display formatter when a separator is provided.
    /// </summary>
    [Fact]
    public void HumanizeUsesStringDisplayFormatterWhenSeparatorIsProvided()
    {
        var humanized = testCollection.Humanize(sc => $"SomeObject #{sc.SomeInt} - {sc.SomeString}", "or");
        Assert.Equal("SomeObject #1 - One, SomeObject #2 - Two, or SomeObject #3 - Three", humanized);
    }

    /// <summary>
    /// Tests that Humanize uses the object display formatter when a separator is provided.
    /// </summary>
    [Fact]
    public void HumanizeUsesObjectDisplayFormatterWhenSeparatorIsProvided()
    {
        var humanized = testCollection.Humanize(sc => sc.SomeInt, "or");
        Assert.Equal("1, 2, or 3", humanized);
    }

    /// <summary>
    /// Tests that Humanize handles null items without throwing an exception.
    /// </summary>
    [Fact]
    public void HumanizeHandlesNullItemsWithoutAnException() =>
        Assert.Null(Record.Exception(() => new object?[] { null, null }.Humanize()));

    /// <summary>
    /// Tests that Humanize handles null string display formatter returns without throwing an exception.
    /// </summary>
    [Fact]
    public void HumanizeHandlesNullStringDisplayFormatterReturnsWithoutAnException() =>
        Assert.Null(Record.Exception(() => new[] { "A", "B", "C" }.Humanize(_ => null!)));

    /// <summary>
    /// Tests that Humanize handles null object display formatter returns without throwing an exception.
    /// </summary>
    [Fact]
    public void HumanizeHandlesNullObjectDisplayFormatterReturnsWithoutAnException() =>
        Assert.Null(Record.Exception(() => new[] { "A", "B", "C" }.Humanize(_ => (object)null!)));

    /// <summary>
    /// Tests that Humanize runs the string display formatter on nulls.
    /// </summary>
    [Fact]
    public void HumanizeRunsStringDisplayFormatterOnNulls() =>
        Assert.Equal("1, (null), and 3", new int?[] { 1, null, 3 }.Humanize(_ => _?.ToString() ?? "(null)"));

    /// <summary>
    /// Tests that Humanize runs the object display formatter on nulls.
    /// </summary>
    [Fact]
    public void HumanizeRunsObjectDisplayFormatterOnNulls() =>
        Assert.Equal("1, 2, and 3", new int?[] { 1, null, 3 }.Humanize(_ => _ ?? 2));

    /// <summary>
    /// Tests that Humanize removes empty items by default.
    /// </summary>
    [Fact]
    public void HumanizeRemovesEmptyItemsByDefault() =>
        Assert.Equal("A and C", new[] { "A", " ", "C" }.Humanize(DummyFormatter));

    /// <summary>
    /// Tests that Humanize trims items by default.
    /// </summary>
    [Fact]
    public void HumanizeTrimsItemsByDefault() =>
        Assert.Equal("A, B, and C", new[] { "A", "  B  ", "C" }.Humanize(DummyFormatter));

    /// <summary>
    /// Use the dummy formatter to ensure tests are testing formatter output rather than input.
    /// </summary>
    static readonly Func<string, string> DummyFormatter = input => input;
}
using System.Collections;

/// <summary>
/// Contains tests for the Inflector class, validating pluralization and singularization methods.
/// </summary>
public class InflectorTests
{
    /// <summary>
    /// Test data for pluralization tests.
    /// </summary>
    public readonly IList<object[]> PluralTestData = [];

    /// <summary>
    /// Tests the Pluralize method with various singular and plural forms.
    /// </summary>
    /// <param name="singular">The singular form of the word.</param>
    /// <param name="plural">The expected plural form of the word.</param>
    [Theory]
    [ClassData(typeof(PluralTestSource))]
    public void Pluralize(string singular, string plural) =>
        Assert.Equal(plural, singular.Pluralize());

    /// <summary>
    /// Tests the Pluralize method with words that have unknown plurality.
    /// </summary>
    /// <param name="singular">The singular form of the word.</param>
    /// <param name="plural">The expected plural form of the word.</param>
    [Theory]
    [ClassData(typeof(PluralTestSource))]
    public void PluralizeWordsWithUnknownPlurality(string singular, string plural)
    {
        Assert.Equal(plural, plural.Pluralize(false));
        Assert.Equal(plural, singular.Pluralize(false));
    }

    /// <summary>
    /// Tests the Singularize method with various singular and plural forms.
    /// </summary>
    /// <param name="singular">The expected singular form of the word.</param>
    /// <param name="plural">The plural form of the word.</param>
    [Theory]
    [ClassData(typeof(PluralTestSource))]
    public void Singularize(string singular, string plural) =>
        Assert.Equal(singular, plural.Singularize());

    /// <summary>
    /// Tests the Singularize method with words that have unknown singularity.
    /// </summary>
    /// <param name="singular">The expected singular form of the word.</param>
    /// <param name="plural">The plural form of the word.</param>
    [Theory]
    [ClassData(typeof(PluralTestSource))]
    public void SingularizeWordsWithUnknownSingularity(string singular, string plural)
    {
        Assert.Equal(singular, singular.Singularize(false));
        Assert.Equal(singular, plural.Singularize(false));
    }

    /// <summary>
    /// Tests the Singularize method with simple words that should be skipped.
    /// </summary>
    /// <param name="singular">The singular form of the word.</param>
    /// <param name="plural">The plural form of the word.</param>
    [Theory]
    [InlineData("tires", "tires")]
    [InlineData("body", "bodies")]
    [InlineData("traxxas", "traxxas")]
    public void SingularizeSkipSimpleWords(string singular, string plural) =>
        Assert.Equal(singular, plural.Singularize(skipSimpleWords: true));

    /// <summary>
    /// Tests the Singularize method with single letter inputs.
    /// </summary>
    /// <param name="input">The single letter input.</param>
    [Theory]
    [InlineData("a")]
    [InlineData("A")]
    [InlineData("s")]
    [InlineData("S")]
    [InlineData("z")]
    [InlineData("Z")]
    [InlineData("1")]
    public void SingularizeSingleLetter(string input) =>
        Assert.Equal(input, input.Singularize());

    /// <summary>
    /// Tests the Titleize method to capitalize words and format the string.
    /// </summary>
    /// <param name="input">The input string to be titleized.</param>
    /// <param name="expectedOutput">The expected titleized output.</param>
    [Theory]
    [InlineData("some title", "Some Title")]
    [InlineData("some-title", "Some Title")]
    [InlineData("sometitle", "Sometitle")]
    [InlineData("some-title: The beginning", "Some Title: The Beginning")]
    [InlineData("some_title:_the_beginning", "Some Title: the Beginning")]
    [InlineData("some title: The_beginning", "Some Title: The Beginning")]
    public void Titleize(string input, string expectedOutput) =>
        Assert.Equal(expectedOutput, input.Titleize());

    /// <summary>
    /// Tests the Titleize method to preserve input with no recognized letters.
    /// </summary>
    /// <param name="input">The input string to be titleized.</param>
    /// <param name="expected">The expected output that should be preserved.</param>
    [Theory]
    [InlineData("Майк", "Майк")]
    [InlineData("@@", "@@")]
    [InlineData("?", "?")]
    [InlineData("123", "123")]
    public void TitleizeShouldPreserveUnrecognizedCharacters(string input, string expected) =>
        Assert.Equal(expected, input.Titleize());

    /// <summary>
    /// Tests the Dasherize method to convert underscores to dashes.
    /// </summary>
    /// <param name="input">The input string to be dasherized.</param>
    /// <param name="expectedOutput">The expected dasherized output.</param>
    [InlineData("some_title", "some-title")]
    [InlineData("some-title", "some-title")]
    [InlineData("some_title_goes_here", "some-title-goes-here")]
    [InlineData("some_title and_another", "some-title and-another")]
    [Theory]
    public void Dasherize(string input, string expectedOutput) =>
        Assert.Equal(input.Dasherize(), expectedOutput);

    /// <summary>
    /// Tests the Hyphenate method to convert underscores to hyphens.
    /// </summary>
    /// <param name="input">The input string to be hyphenated.</param>
    /// <param name="expectedOutput">The expected hyphenated output.</param>
    [InlineData("some_title", "some-title")]
    [InlineData("some-title", "some-title")]
    [InlineData("some_title_goes_here", "some-title-goes-here")]
    [InlineData("some_title and_another", "some-title and-another")]
    [Theory]
    public void Hyphenate(string input, string expectedOutput) =>
        Assert.Equal(input.Hyphenate(), expectedOutput);

    /// <summary>
    /// Tests the Pascalize method to convert strings to PascalCase.
    /// </summary>
    /// <param name="input">The input string to be pascalized.</param>
    /// <param name="expectedOutput">The expected pascalized output.</param>
    [Theory]
    [InlineData("customer", "Customer")]
    [InlineData("CUSTOMER", "CUSTOMER")]
    [InlineData("CUStomer", "CUStomer")]
    [InlineData("customer_name", "CustomerName")]
    [InlineData("customer_first_name", "CustomerFirstName")]
    [InlineData("customer_first_name goes here", "CustomerFirstNameGoesHere")]
    [InlineData("customer name", "CustomerName")]
    [InlineData("customer   name", "CustomerName")]
    [InlineData("customer-first-name", "CustomerFirstName")]
    [InlineData("_customer-first-name", "CustomerFirstName")]
    [InlineData(" customer__first--name", "CustomerFirstName")]
    public void Pascalize(string input, string expectedOutput) =>
        Assert.Equal(expectedOutput, input.Pascalize());

    /// <summary>
    /// Tests the Camelize method to convert strings to camelCase.
    /// </summary>
    /// <param name="input">The input string to be camelized.</param>
    /// <param name="expectedOutput">The expected camelized output.</param>
    [Theory]
    [InlineData("customer", "customer")]
    [InlineData("CUSTOMER", "cUSTOMER")]
    [InlineData("CUStomer", "cUStomer")]
    [InlineData("customer_name", "customerName")]
    [InlineData("customer_first_name", "customerFirstName")]
    [InlineData("customer_first_name goes here", "customerFirstNameGoesHere")]
    [InlineData("customer name", "customerName")]
    [InlineData("customer   name", "customerName")]
    [InlineData("", "")]
    public void Camelize(string input, string expectedOutput) =>
        Assert.Equal(expectedOutput, input.Camelize());

    /// <summary>
    /// Tests the Underscore method to convert strings to snake_case.
    /// </summary>
    /// <param name="input">The input string to be underscored.</param>
    /// <param name="expectedOutput">The expected underscored output.</param>
    [Theory]
    [InlineData("SomeTitle", "some_title")]
    [InlineData("someTitle", "some_title")]
    [InlineData("some title", "some_title")]
    [InlineData("some title that will be underscored", "some_title_that_will_be_underscored")]
    [InlineData("SomeTitleThatWillBeUnderscored", "some_title_that_will_be_underscored")]
    [InlineData("SomeForeignWordsLikeÄgyptenÑu", "some_foreign_words_like_ägypten_ñu")]
    [InlineData("Some wordsTo be Underscored", "some_words_to_be_underscored")]
    public void Underscore(string input, string expectedOutput) =>
        Assert.Equal(expectedOutput, input.Underscore());

    /// <summary>
    /// Tests the Kebaberize method to convert strings to kebab-case.
    /// </summary>
    /// <param name="input">The input string to be kebaberized.</param>
    /// <param name="expectedOutput">The expected kebaberized output.</param>
    [Theory]
    [InlineData("SomeWords", "some-words")]
    [InlineData("SOME words TOGETHER", "some-words-together")]
    [InlineData("A spanish word EL niño", "a-spanish-word-el-niño")]
    [InlineData("SomeForeignWords ÆgÑuÄgypten", "some-foreign-words-æg-ñu-ägypten")]
    [InlineData("A VeryShortSENTENCE", "a-very-short-sentence")]
    public void Kebaberize(string input, string expectedOutput) =>
        Assert.Equal(expectedOutput, input.Kebaberize());
}

/// <summary>
/// Provides test data for pluralization tests.
/// </summary>
class PluralTestSource : IEnumerable<object[]>
{
    /// <summary>
    /// Returns an enumerator that iterates through the test data.
    /// </summary>
    /// <returns>An enumerator that iterates through the test data.</returns>
    public IEnumerator<object[]> GetEnumerator()
    {
        yield return ["search", "searches"];
        yield return ["switch", "switches"];
        yield return ["fix", "fixes"];
        yield return ["box", "boxes"];
        yield return ["process", "processes"];
        yield return ["address", "addresses"];
        yield return ["case", "cases"];
        yield return ["stack", "stacks"];
        yield return ["wish", "wishes"];
        yield return ["fish", "fish"];

        yield return ["category", "categories"];
        yield return ["query", "queries"];
        yield return ["ability", "abilities"];
        yield return ["agency", "agencies"];
        yield return ["movie", "movies"];

        yield return ["archive", "archives"];

        yield return ["index", "indices"];

        yield return ["wife", "wives"];
        yield return ["safe", "saves"];
        yield return ["half", "halves"];

        yield return ["glove", "gloves"];
        yield return ["move", "moves"];

        yield return ["salesperson", "salespeople"];
        yield return ["person", "people"];

        yield return ["spokesman", "spokesmen"];
        yield return ["man", "men"];
        yield return ["woman", "women"];
        yield return ["freshman", "freshmen"];
        yield return ["chairman", "chairmen"];
        yield return ["human", "humans"];
        yield return ["personnel", "personnel"];
        yield return ["staff", "staff"];
        yield return ["training", "training"];

        yield return ["basis", "bases"];
        yield return ["diagnosis", "diagnoses"];

        yield return ["datum", "data"];
        yield return ["medium", "media"];
        yield return ["analysis", "analyses"];

        yield return ["node_child", "node_children"];
        yield return ["child", "children"];

        yield return ["experience", "experiences"];
        yield return ["day", "days"];

        yield return ["comment", "comments"];
        yield return ["foobar", "foobars"];
        yield return ["newsletter", "newsletters"];

        yield return ["old_news", "old_news"];
        yield return ["news", "news"];

        yield return ["series", "series"];
        yield return ["species", "species"];

        yield return ["quiz", "quizzes"];

        yield return ["perspective", "perspectives"];

        yield return ["ox", "oxen"];
        yield return ["photo", "photos"];
        yield return ["buffalo", "buffaloes"];
        yield return ["tomato", "tomatoes"];
        yield return ["dwarf", "dwarves"];
        yield return ["elf", "elves"];
        yield return ["information", "information"];
        yield return ["equipment", "equipment"];
        yield return ["bus", "buses"];
        yield return ["status", "statuses"];
        yield return ["status_code", "status_codes"];
        yield return ["mouse", "mice"];

        yield return ["louse", "lice"];
        yield return ["house", "houses"];
        yield return ["octopus", "octopi"];
        yield return ["alias", "aliases"];
        yield return ["portfolio", "portfolios"];
        yield return ["criterion", "criteria"];

        yield return ["vertex", "vertices"];
        yield return ["matrix", "matrices"];

        yield return ["axis", "axes"];
        yield return ["testis", "testes"];
        yield return ["crisis", "crises"];

        yield return ["corn", "corn"];
        yield return ["milk", "milk"];
        yield return ["rice", "rice"];
        yield return ["shoe", "shoes"];

        yield return ["horse", "horses"];
        yield return ["prize", "prizes"];
        yield return ["edge", "edges"];

        /* Tests added by Bas Jansen */
        yield return ["goose", "geese"];
        yield return ["deer", "deer"];
        yield return ["sheep", "sheep"];
        yield return ["wolf", "wolves"];
        yield return ["volcano", "volcanoes"];
        yield return ["aircraft", "aircraft"];
        yield return ["alumna", "alumnae"];
        yield return ["alumnus", "alumni"];
        yield return ["fungus", "fungi"];

        yield return ["water", "water"];
        yield return ["waters", "waters"];
        yield return ["semen", "semen"];
        yield return ["sperm", "sperm"];

        yield return ["wave", "waves"];

        yield return ["campus", "campuses"];

        yield return ["is", "are"];

        yield return ["addendum", "addenda"];
        yield return ["alga", "algae"];
        yield return ["appendix", "appendices"];
        yield return ["bias", "biases"];
        yield return ["bison", "bison"];
        yield return ["blitz", "blitzes"];
        yield return ["buzz", "buzzes"];
        yield return ["cactus", "cacti"];
        yield return ["corps", "corps"];
        yield return ["curriculum", "curricula"];
        yield return ["die", "dice"];
        yield return ["echo", "echoes"];
        yield return ["ellipsis", "ellipses"];
        yield return ["elk", "elk"];
        yield return ["emphasis", "emphases"];
        yield return ["embargo", "embargoes"];
        yield return ["focus", "foci"];
        yield return ["foot", "feet"];
        yield return ["fuse", "fuses"];
        yield return ["grass", "grass"];
        yield return ["hair", "hair"];
        yield return ["hero", "heroes"];
        yield return ["hippopotamus", "hippopotami"];
        yield return ["hoof", "hooves"];
        yield return ["iris", "irises"];
        yield return ["larva", "larvae"];
        yield return ["leaf", "leaves"];
        yield return ["loaf", "loaves"];
        yield return ["luggage", "luggage"];
        yield return ["means", "means"];
        yield return ["mail", "mail"];
        yield return ["millennium", "millennia"];
        yield return ["moose", "moose"];
        yield return ["mosquito", "mosquitoes"];
        yield return ["mud", "mud"];
        yield return ["nucleus", "nuclei"];
        yield return ["neurosis", "neuroses"];
        yield return ["oasis", "oases"];
        yield return ["offspring", "offspring"];
        yield return ["paralysis", "paralyses"];
        yield return ["phenomenon", "phenomena"];
        yield return ["potato", "potatoes"];
        yield return ["radius", "radii"];
        yield return ["salmon", "salmon"];
        yield return ["scissors", "scissors"];
        yield return ["shrimp", "shrimp"];
        yield return ["someone", "someone"];
        yield return ["stimulus", "stimuli"];
        yield return ["swine", "swine"];
        yield return ["syllabus", "syllabi"];
        yield return ["that", "those"];
        yield return ["thief", "thieves"];
        yield return ["this", "these"];
        yield return ["tie", "ties"];
        yield return ["tooth", "teeth"];
        yield return ["torpedo", "torpedoes"];
        yield return ["trellis", "trellises"];
        yield return ["trout", "trout"];
        yield return ["tuna", "tuna"];
        yield return ["vertebra", "vertebrae"];
        yield return ["veto", "vetoes"];
        yield return ["virus", "viruses"];
        yield return ["walrus", "walruses"];
        yield return ["waltz", "waltzes"];
        yield return ["zombie", "zombies"];

        yield return ["cookie", "cookies"];
        yield return ["bookie", "bookies"];
        yield return ["rookie", "rookies"];
        yield return ["roomie", "roomies"];
        yield return ["smoothie", "smoothies"];

        //Issue #789
        yield return ["cache", "caches"];

        //Issue #975, added by Alex Boutin
        yield return ["ex", "exes"];
        yield return ["", ""];

        //Issue #1100
        yield return ["doe", "does"];
        yield return ["hoe", "hoes"];
        yield return ["toe", "toes"];
        yield return ["woe", "woes"];

        //Issue #1132
        yield return ["metadata", "metadata"];

        //Issue #1154
        yield return ["a", "as"];
        yield return ["A", "As"];
        yield return ["s", "ss"];
        yield return ["S", "Ss"];
        yield return ["z", "zs"];
        yield return ["Z", "Zs"];
        yield return ["1", "1s"];

        //Issue #1252
        yield return ["pliers", "pliers"];
        yield return ["sheers", "sheers"];
        yield return ["valve", "valves"];
        yield return ["clothes", "clothes"];
        yield return ["lens", "lenses"];
        yield return ["apparatus", "apparatus"];
        yield return ["clove", "cloves"];
        yield return ["chassis", "chassis"];
        yield return ["explosive", "explosives"];
        yield return ["debris", "debris"];

        //Issue #1042
        yield return ["database", "databases"];
    }

    /// <summary>
    /// Returns an enumerator that iterates through the collection.
    /// </summary>
    /// <returns>An enumerator that iterates through the collection.</returns>
    IEnumerator IEnumerable.GetEnumerator() =>
        GetEnumerator();
}
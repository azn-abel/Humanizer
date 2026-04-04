namespace Humanizer;

/// <summary>
/// Abstract class that provides methods to convert numbers to their word representation 
/// based on grammatical gender.
/// </summary>
abstract class GenderedNumberToWordsConverter : INumberToWordsConverter
{
    /// <summary>
    /// The default grammatical gender used for conversions.
    /// </summary>
    readonly GrammaticalGender defaultGender;

    /// <summary>
    /// Initializes a new instance of the <see cref="GenderedNumberToWordsConverter"/> class 
    /// with the specified default grammatical gender.
    /// </summary>
    /// <param name="defaultGender">The default grammatical gender for number conversion.</param>
    protected GenderedNumberToWordsConverter(GrammaticalGender defaultGender = GrammaticalGender.Masculine)
    {
        this.defaultGender = defaultGender;
    }

    /// <inheritdoc/>
    /// <summary>
    /// Converts the specified number to its word representation using the default grammatical gender.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <returns>The word representation of the number.</returns>
    public string Convert(long number) =>
        Convert(number, defaultGender);

    /// <inheritdoc/>
    /// <summary>
    /// Converts the specified number to its word representation using the specified word form.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="wordForm">The word form to use for conversion.</param>
    /// <returns>The word representation of the number.</returns>
    public string Convert(long number, WordForm wordForm) =>
        Convert(number, wordForm, defaultGender);

    /// <inheritdoc/>
    /// <summary>
    /// Converts the specified number to its word representation, optionally adding "and".
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="addAnd">Indicates whether to add "and" in the word representation.</param>
    /// <returns>The word representation of the number.</returns>
    public string Convert(long number, bool addAnd) =>
        Convert(number, defaultGender);

    /// <inheritdoc/>
    /// <summary>
    /// Converts the specified number to its word representation using the specified word form 
    /// and optionally adding "and".
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="addAnd">Indicates whether to add "and" in the word representation.</param>
    /// <param name="wordForm">The word form to use for conversion.</param>
    /// <returns>The word representation of the number.</returns>
    public string Convert(long number, bool addAnd, WordForm wordForm) =>
        Convert(number, wordForm, defaultGender, addAnd);

    /// <inheritdoc/>
    /// <summary>
    /// Converts the specified number to its word representation using the specified grammatical gender.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="gender">The grammatical gender to use for conversion.</param>
    /// <param name="addAnd">Indicates whether to add "and" in the word representation.</param>
    /// <returns>The word representation of the number.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the number is out of range.</exception>
    public abstract string Convert(long number, GrammaticalGender gender, bool addAnd = true);

    /// <inheritdoc/>
    /// <summary>
    /// Converts the specified number to its word representation using the specified word form 
    /// and grammatical gender.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="wordForm">The word form to use for conversion.</param>
    /// <param name="gender">The grammatical gender to use for conversion.</param>
    /// <param name="addAnd">Indicates whether to add "and" in the word representation.</param>
    /// <returns>The word representation of the number.</returns>
    public virtual string Convert(long number, WordForm wordForm, GrammaticalGender gender, bool addAnd = true) =>
        Convert(number, gender, addAnd);

    /// <inheritdoc/>
    /// <summary>
    /// Converts the specified integer to its ordinal word representation using the default grammatical gender.
    /// </summary>
    /// <param name="number">The integer to convert.</param>
    /// <returns>The ordinal word representation of the integer.</returns>
    public string ConvertToOrdinal(int number) =>
        ConvertToOrdinal(number, defaultGender);

    /// <inheritdoc/>
    /// <summary>
    /// Converts the specified integer to its ordinal word representation using the specified grammatical gender.
    /// </summary>
    /// <param name="number">The integer to convert.</param>
    /// <param name="gender">The grammatical gender to use for conversion.</param>
    /// <returns>The ordinal word representation of the integer.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the number is out of range.</exception>
    public abstract string ConvertToOrdinal(int number, GrammaticalGender gender);

    /// <inheritdoc/>
    /// <summary>
    /// Converts the specified integer to its ordinal word representation using the specified word form 
    /// and the default grammatical gender.
    /// </summary>
    /// <param name="number">The integer to convert.</param>
    /// <param name="wordForm">The word form to use for conversion.</param>
    /// <returns>The ordinal word representation of the integer.</returns>
    public string ConvertToOrdinal(int number, WordForm wordForm) =>
        ConvertToOrdinal(number, defaultGender, wordForm);

    /// <inheritdoc/>
    /// <summary>
    /// Converts the specified integer to its ordinal word representation using the specified grammatical gender 
    /// and word form.
    /// </summary>
    /// <param name="number">The integer to convert.</param>
    /// <param name="gender">The grammatical gender to use for conversion.</param>
    /// <param name="wordForm">The word form to use for conversion.</param>
    /// <returns>The ordinal word representation of the integer.</returns>
    public virtual string ConvertToOrdinal(int number, GrammaticalGender gender, WordForm wordForm) =>
        ConvertToOrdinal(number, gender);

    /// <inheritdoc/>
    /// <summary>
    /// Converts the specified integer to a tuple representation using the default grammatical gender.
    /// </summary>
    /// <param name="number">The integer to convert.</param>
    /// <returns>The tuple representation of the integer.</returns>
    public virtual string ConvertToTuple(int number) =>
        Convert(number);
}
namespace pt;

/// <summary>
/// Contains tests for converting numbers to words in Portuguese.
/// </summary>
[UseCulture("pt")]
public class NumberToWordsTests
{
    /// <summary>
    /// Tests the conversion of numbers to their word representation.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="expected">The expected word representation of the number.</param>
    [Theory]
    [InlineData(0, "zero")]
    [InlineData(1, "um")]
    [InlineData(2, "dois")]
    [InlineData(3, "três")]
    [InlineData(4, "quatro")]
    [InlineData(5, "cinco")]
    [InlineData(6, "seis")]
    [InlineData(7, "sete")]
    [InlineData(8, "oito")]
    [InlineData(9, "nove")]
    [InlineData(10, "dez")]
    [InlineData(11, "onze")]
    [InlineData(12, "doze")]
    [InlineData(13, "treze")]
    [InlineData(14, "quatorze")]
    [InlineData(15, "quinze")]
    [InlineData(16, "dezasseis")]
    [InlineData(17, "dezassete")]
    [InlineData(18, "dezoito")]
    [InlineData(19, "dezanove")]
    [InlineData(20, "vinte")]
    [InlineData(30, "trinta")]
    [InlineData(40, "quarenta")]
    [InlineData(50, "cinquenta")]
    [InlineData(51, "cinquenta e um")]
    [InlineData(60, "sessenta")]
    [InlineData(66, "sessenta e seis")]
    [InlineData(70, "setenta")]
    [InlineData(80, "oitenta")]
    [InlineData(90, "noventa")]
    [InlineData(100, "cem")]
    [InlineData(200, "duzentos")]
    [InlineData(300, "trezentos")]
    [InlineData(400, "quatrocentos")]
    [InlineData(500, "quinhentos")]
    [InlineData(600, "seiscentos")]
    [InlineData(700, "setecentos")]
    [InlineData(800, "oitocentos")]
    [InlineData(900, "novecentos")]
    [InlineData(1000, "mil")]
    [InlineData(2000, "dois mil")]
    [InlineData(3000, "três mil")]
    [InlineData(4000, "quatro mil")]
    [InlineData(5000, "cinco mil")]
    [InlineData(6000, "seis mil")]
    [InlineData(7000, "sete mil")]
    [InlineData(8000, "oito mil")]
    [InlineData(9000, "nove mil")]
    [InlineData(10000, "dez mil")]
    [InlineData(100000, "cem mil")]
    [InlineData(1000000, "um milhão")]
    [InlineData(1000000000, "mil milhões")]
    [InlineData(37, "trinta e sete")]
    [InlineData(637, "seiscentos e trinta e sete")]
    [InlineData(1637, "mil seiscentos e trinta e sete")]
    [InlineData(61637, "sessenta e um mil seiscentos e trinta e sete")]
    [InlineData(961637, "novecentos e sessenta e um mil seiscentos e trinta e sete")]
    [InlineData(5961637, "cinco milhões novecentos e sessenta e um mil seiscentos e trinta e sete")]
    [InlineData(25961637, "vinte e cinco milhões novecentos e sessenta e um mil seiscentos e trinta e sete")]
    [InlineData(425961637, "quatrocentos e vinte e cinco milhões novecentos e sessenta e um mil seiscentos e trinta e sete")]
    [InlineData(10000000, "dez milhões")]
    [InlineData(100000000, "cem milhões")]
    [InlineData(1101111101, "mil milhões cento e um milhões cento e onze mil cento e um")]
    [InlineData(111, "cento e onze")]
    [InlineData(1111, "mil cento e onze")]
    [InlineData(1111101, "um milhão cento e onze mil cento e um")]
    [InlineData(111111, "cento e onze mil cento e onze")]
    [InlineData(1111111, "um milhão cento e onze mil cento e onze")]
    [InlineData(11111111, "onze milhões cento e onze mil cento e onze")]
    [InlineData(111111111, "cento e onze milhões cento e onze mil cento e onze")]
    [InlineData(1111111111, "mil milhões cento e onze milhões cento e onze mil cento e onze")]
    [InlineData(122, "cento e vinte e dois")]
    [InlineData(123, "cento e vinte e três")]
    [InlineData(1234, "mil duzentos e trinta e quatro")]
    [InlineData(12345, "doze mil trezentos e quarenta e cinco")]
    [InlineData(123456, "cento e vinte e três mil quatrocentos e cinquenta e seis")]
    [InlineData(1234567, "um milhão duzentos e trinta e quatro mil quinhentos e sessenta e sete")]
    [InlineData(12345678, "doze milhões trezentos e quarenta e cinco mil seiscentos e setenta e oito")]
    [InlineData(123456789, "cento e vinte e três milhões quatrocentos e cinquenta e seis mil setecentos e oitenta e nove")]
    [InlineData(1234567890, "mil milhões duzentos e trinta e quatro milhões quinhentos e sessenta e sete mil oitocentos e noventa")]
    [InlineData(1999, "mil novecentos e noventa e nove")]
    [InlineData(2000000, "dois milhões")]
    [InlineData(2000000000, "dois mil milhões")]
    [InlineData(2001000000, "dois mil milhões um milhão")]
    [InlineData(2014, "dois mil e quatorze")]
    [InlineData(2048, "dois mil e quarenta e oito")]
    [InlineData(21, "vinte e um")]
    [InlineData(211, "duzentos e onze")]
    [InlineData(2111101, "dois milhões cento e onze mil cento e um")]
    [InlineData(221, "duzentos e vinte e um")]
    [InlineData(3501, "três mil quinhentos e um")]
    [InlineData(8100, "oito mil e cem")]
    [InlineData(999999999999, "novecentos e noventa e nove mil milhões novecentos e noventa e nove milhões novecentos e noventa e nove mil novecentos e noventa e nove")]
    [InlineData(-999999999999, "menos novecentos e noventa e nove mil milhões novecentos e noventa e nove milhões novecentos e noventa e nove mil novecentos e noventa e nove")]
    public void ToWords(long number, string expected) =>
        Assert.Equal(expected, number.ToWords());

    /// <summary>
    /// Tests the conversion of numbers to their feminine word representation.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="expected">The expected feminine word representation of the number.</param>
    [Theory]
    [InlineData(0, "zero")]
    [InlineData(1, "uma")]
    [InlineData(2, "duas")]
    [InlineData(3, "três")]
    [InlineData(11, "onze")]
    [InlineData(21, "vinte e uma")]
    [InlineData(122, "cento e vinte e duas")]
    [InlineData(232, "duzentas e trinta e duas")]
    [InlineData(343, "trezentas e quarenta e três")]
    [InlineData(3501, "três mil quinhentas e uma")]
    [InlineData(100, "cem")]
    [InlineData(1000, "mil")]
    [InlineData(111, "cento e onze")]
    [InlineData(1111, "mil cento e onze")]
    [InlineData(111111, "cento e onze mil cento e onze")]
    [InlineData(1111101, "um milhão cento e onze mil cento e uma")]
    [InlineData(1111111, "um milhão cento e onze mil cento e onze")]
    [InlineData(2111102, "dois milhões cento e onze mil cento e duas")]
    [InlineData(3111101, "três milhões cento e onze mil cento e uma")]
    [InlineData(1101111101, "mil milhões cento e um milhões cento e onze mil cento e uma")]
    [InlineData(2101111101, "dois mil milhões cento e um milhões cento e onze mil cento e uma")]
    [InlineData(1234, "mil duzentas e trinta e quatro")]
    [InlineData(8100, "oito mil e cem")]
    [InlineData(12345, "doze mil trezentas e quarenta e cinco")]
    public void ToFeminineWords(int number, string expected) =>
        Assert.Equal(expected, number.ToWords(GrammaticalGender.Feminine));

    /// <summary>
    /// Tests the conversion of numbers to their ordinal word representation.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="words">The expected ordinal word representation of the number.</param>
    public void ToOrdinalWords(int number, string words) =>
        Assert.Equal(words, number.ToOrdinalWords());

    /// <summary>
    /// Tests the conversion of numbers to their feminine ordinal word representation.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="words">The expected feminine ordinal word representation of the number.</param>
    public void ToFeminineOrdinalWords(int number, string words) =>
        Assert.Equal(words, number.ToOrdinalWords(GrammaticalGender.Feminine));
}
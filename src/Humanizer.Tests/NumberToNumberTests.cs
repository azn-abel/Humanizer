public class NumberToNumberTests
{
    /// <summary>
    /// Tests the conversion of an integer to tens.
    /// </summary>
    [Fact]
    public void IntToTens()
    {
        const int number = 1;
        Assert.Equal(10, number.Tens());
    }

    /// <summary>
    /// Tests the conversion of an unsigned integer to tens.
    /// </summary>
    [Fact]
    public void UintToTens()
    {
        const uint number = 1;
        Assert.Equal(10U, number.Tens());
    }

    /// <summary>
    /// Tests the conversion of a long to tens.
    /// </summary>
    [Fact]
    public void LongToTens()
    {
        const long number = 1;
        Assert.Equal(10L, number.Tens());
    }

    /// <summary>
    /// Tests the conversion of an unsigned long to tens.
    /// </summary>
    [Fact]
    public void UlongToTens()
    {
        const ulong number = 1;
        Assert.Equal(10UL, number.Tens());
    }

    /// <summary>
    /// Tests the conversion of a double to tens.
    /// </summary>
    [Fact]
    public void DoubleToTens()
    {
        const double number = 1;
        Assert.Equal(10d, number.Tens());
    }

    /// <summary>
    /// Tests the conversion of an integer to hundreds.
    /// </summary>
    [Fact]
    public void IntToHundreds()
    {
        const int number = 2;
        Assert.Equal(200, number.Hundreds());
    }

    /// <summary>
    /// Tests the conversion of an unsigned integer to hundreds.
    /// </summary>
    [Fact]
    public void UintToHundreds()
    {
        const uint number = 2;
        Assert.Equal(200U, number.Hundreds());
    }

    /// <summary>
    /// Tests the conversion of a long to hundreds.
    /// </summary>
    [Fact]
    public void LongToHundreds()
    {
        const long number = 2;
        Assert.Equal(200L, number.Hundreds());
    }

    /// <summary>
    /// Tests the conversion of an unsigned long to hundreds.
    /// </summary>
    [Fact]
    public void UlongToHundreds()
    {
        const ulong number = 2;
        Assert.Equal(200UL, number.Hundreds());
    }

    /// <summary>
    /// Tests the conversion of a double to hundreds.
    /// </summary>
    [Fact]
    public void DoubleToHundreds()
    {
        const double number = 2;
        Assert.Equal(200d, number.Hundreds());
    }

    /// <summary>
    /// Tests the conversion of an integer to thousands.
    /// </summary>
    [Fact]
    public void IntToThousands()
    {
        const int number = 3;
        Assert.Equal(3000, number.Thousands());
    }

    /// <summary>
    /// Tests the conversion of an unsigned integer to thousands.
    /// </summary>
    [Fact]
    public void UintToThousands()
    {
        const uint number = 3;
        Assert.Equal(3000U, number.Thousands());
    }

    /// <summary>
    /// Tests the conversion of a long to thousands.
    /// </summary>
    [Fact]
    public void LongToThousands()
    {
        const long number = 3;
        Assert.Equal(3000L, number.Thousands());
    }

    /// <summary>
    /// Tests the conversion of an unsigned long to thousands.
    /// </summary>
    [Fact]
    public void UlongToThousands()
    {
        const ulong number = 3;
        Assert.Equal(3000UL, number.Thousands());
    }

    /// <summary>
    /// Tests the conversion of a double to thousands.
    /// </summary>
    [Fact]
    public void DoubleToThousands()
    {
        const double number = 3;
        Assert.Equal(3000d, number.Thousands());
    }

    /// <summary>
    /// Tests the conversion of an integer to millions.
    /// </summary>
    [Fact]
    public void IntToMillions()
    {
        const int number = 4;
        Assert.Equal(4000000, number.Millions());
    }

    /// <summary>
    /// Tests the conversion of an unsigned integer to millions.
    /// </summary>
    [Fact]
    public void UintToMillions()
    {
        const uint number = 4;
        Assert.Equal(4000000U, number.Millions());
    }

    /// <summary>
    /// Tests the conversion of a long to millions.
    /// </summary>
    [Fact]
    public void LongToMillions()
    {
        const long number = 4;
        Assert.Equal(4000000L, number.Millions());
    }

    /// <summary>
    /// Tests the conversion of an unsigned long to millions.
    /// </summary>
    [Fact]
    public void UlongToMillions()
    {
        const ulong number = 4;
        Assert.Equal(4000000UL, number.Millions());
    }

    /// <summary>
    /// Tests the conversion of a double to millions.
    /// </summary>
    [Fact]
    public void DoubleToMillions()
    {
        const double number = 4;
        Assert.Equal(4000000d, number.Millions());
    }

    /// <summary>
    /// Tests the conversion of an integer to billions.
    /// </summary>
    [Fact]
    public void IntToBillions()
    {
        const int number = 1;
        Assert.Equal(1000000000, number.Billions());
    }

    /// <summary>
    /// Tests the conversion of an unsigned integer to billions.
    /// </summary>
    [Fact]
    public void UintToBillions()
    {
        const uint number = 1;
        Assert.Equal(1000000000U, number.Billions());
    }

    /// <summary>
    /// Tests the conversion of a long to billions.
    /// </summary>
    [Fact]
    public void LongToBillions()
    {
        const long number = 1;
        Assert.Equal(1000000000L, number.Billions());
    }

    /// <summary>
    /// Tests the conversion of an unsigned long to billions.
    /// </summary>
    [Fact]
    public void UlongToBillions()
    {
        const ulong number = 1;
        Assert.Equal(1000000000UL, number.Billions());
    }

    /// <summary>
    /// Tests the conversion of a double to billions.
    /// </summary>
    [Fact]
    public void DoubleToBillions()
    {
        const double number = 1;
        Assert.Equal(1000000000d, number.Billions());
    }
}
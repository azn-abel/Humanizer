namespace Humanizer
{
    /// <summary>
    /// Base class for converting numbers to words in French, handling gender variations.
    /// </summary>
    abstract class FrenchNumberToWordsConverterBase : GenderedNumberToWordsConverter
    {
        /// <summary>
        /// The mapping of units in French.
        /// </summary>
        static readonly string[] UnitsMap = ["zéro", "un", "deux", "trois", "quatre", "cinq", "six", "sept", "huit", "neuf", "dix", "onze", "douze", "treize", "quatorze", "quinze", "seize", "dix-sept", "dix-huit", "dix-neuf"];
        
        /// <summary>
        /// The mapping of tens in French.
        /// </summary>
        static readonly string[] TensMap = ["zéro", "dix", "vingt", "trente", "quarante", "cinquante", "soixante", "septante", "octante", "nonante"];

        /// <summary>
        /// Converts a number to its French word representation.
        /// </summary>
        /// <param name="number">The number to convert.</param>
        /// <param name="gender">The grammatical gender to use for the conversion.</param>
        /// <param name="addAnd">Indicates whether to add "et" for certain numbers.</param>
        /// <returns>The French word representation of the number.</returns>
        public override string Convert(long number, GrammaticalGender gender, bool addAnd = true)
        {
            if (number == 0)
            {
                return UnitsMap[0];
            }

            var parts = new List<string>();

            if (number < 0)
            {
                parts.Add("moins");
                number = -number;
            }

            CollectParts(parts, ref number, 1000000000000000000, "trillion");
            CollectParts(parts, ref number, 1000000000000000, "billiard");
            CollectParts(parts, ref number, 1000000000000, "billion");
            CollectParts(parts, ref number, 1000000000, "milliard");
            CollectParts(parts, ref number, 1000000, "million");
            CollectThousands(parts, ref number, 1000, "mille");

            CollectPartsUnderAThousand(parts, number, gender, true);

            return string.Join(" ", parts);
        }

        /// <summary>
        /// Converts a number to its ordinal representation in French.
        /// </summary>
        /// <param name="number">The number to convert.</param>
        /// <param name="gender">The grammatical gender to use for the conversion.</param>
        /// <returns>The French ordinal representation of the number.</returns>
        public override string ConvertToOrdinal(int number, GrammaticalGender gender)
        {
            if (number == 1)
            {
                return gender == GrammaticalGender.Feminine ? "première" : "premier";
            }

            var convertedNumber = Convert(number);

            if (convertedNumber.EndsWith('s') && !convertedNumber.EndsWith("trois"))
            {
                convertedNumber = convertedNumber.TrimEnd('s');
            }
            else if (convertedNumber.EndsWith("cinq"))
            {
                convertedNumber += "u";
            }
            else if (convertedNumber.EndsWith("neuf"))
            {
                convertedNumber = convertedNumber.TrimEnd('f') + "v";
            }

            if (convertedNumber.StartsWith("un "))
            {
                convertedNumber = convertedNumber[3..];
            }

            if (number == 0)
            {
                convertedNumber += "t";
            }

            convertedNumber = convertedNumber.TrimEnd('e');
            convertedNumber += "ième";
            return convertedNumber;
        }

        /// <summary>
        /// Gets the unit representation of a number in French based on its grammatical gender.
        /// </summary>
        /// <param name="number">The number to get the unit for.</param>
        /// <param name="gender">The grammatical gender to use.</param>
        /// <returns>The French word representation of the unit.</returns>
        protected static string GetUnits(long number, GrammaticalGender gender)
        {
            if (number == 1 && gender == GrammaticalGender.Feminine)
            {
                return "une";
            }

            return UnitsMap[number];
        }

        /// <summary>
        /// Collects the hundreds part of a number and adds it to the parts list.
        /// </summary>
        /// <param name="parts">The list of parts to add to.</param>
        /// <param name="number">The number to process.</param>
        /// <param name="d">The divisor for hundreds.</param>
        /// <param name="form">The form to use for the hundreds.</param>
        /// <param name="pluralize">Indicates whether to pluralize the form.</param>
        static void CollectHundreds(List<string> parts, ref long number, long d, string form, bool pluralize)
        {
            if (number < d)
            {
                return;
            }

            var result = number / d;
            if (result == 1)
            {
                parts.Add(form);
            }
            else
            {
                parts.Add(GetUnits(result, GrammaticalGender.Masculine));
                if (number % d == 0 && pluralize)
                {
                    parts.Add(form + "s");
                }
                else
                {
                    parts.Add(form);
                }
            }

            number %= d;
        }

        /// <summary>
        /// Collects the parts of a number and adds them to the parts list.
        /// </summary>
        /// <param name="parts">The list of parts to add to.</param>
        /// <param name="number">The number to process.</param>
        /// <param name="d">The divisor for the parts.</param>
        /// <param name="form">The form to use for the parts.</param>
        void CollectParts(List<string> parts, ref long number, long d, string form)
        {
            if (number < d)
            {
                return;
            }

            var result = number / d;

            CollectPartsUnderAThousand(parts, result, GrammaticalGender.Masculine, true);

            if (result == 1)
            {
                parts.Add(form);
            }
            else
            {
                parts.Add(form + "s");
            }

            number %= d;
        }

        /// <summary>
        /// Collects the parts of a number that are under a thousand and adds them to the parts list.
        /// </summary>
        /// <param name="parts">The list of parts to add to.</param>
        /// <param name="number">The number to process.</param>
        /// <param name="gender">The grammatical gender to use.</param>
        /// <param name="pluralize">Indicates whether to pluralize the form.</param>
        void CollectPartsUnderAThousand(List<string> parts, long number, GrammaticalGender gender, bool pluralize)
        {
            CollectHundreds(parts, ref number, 100, "cent", pluralize);

            if (number > 0)
            {
                CollectPartsUnderAHundred(parts, ref number, gender, pluralize);
            }
        }

        /// <summary>
        /// Collects the thousands part of a number and adds it to the parts list.
        /// </summary>
        /// <param name="parts">The list of parts to add to.</param>
        /// <param name="number">The number to process.</param>
        /// <param name="d">The divisor for thousands.</param>
        /// <param name="form">The form to use for the thousands.</param>
        void CollectThousands(List<string> parts, ref long number, int d, string form)
        {
            if (number < d)
            {
                return;
            }

            var result = number / d;
            if (result > 1)
            {
                CollectPartsUnderAThousand(parts, result, GrammaticalGender.Masculine, false);
            }

            parts.Add(form);

            number %= d;
        }

        /// <summary>
        /// Collects the parts of a number that are under a hundred and adds them to the parts list.
        /// </summary>
        /// <param name="parts">The list of parts to add to.</param>
        /// <param name="number">The number to process.</param>
        /// <param name="gender">The grammatical gender to use.</param>
        /// <param name="pluralize">Indicates whether to pluralize the form.</param>
        protected virtual void CollectPartsUnderAHundred(List<string> parts, ref long number, GrammaticalGender gender, bool pluralize)
        {
            if (number < 20)
            {
                parts.Add(GetUnits(number, gender));
            }
            else
            {
                var units = number % 10;
                var tens = GetTens(number / 10);
                if (units == 0)
                {
                    parts.Add(tens);
                }
                else if (units == 1)
                {
                    parts.Add(tens);
                    parts.Add("et");
                    parts.Add(GetUnits(1, gender));
                }
                else
                {
                    parts.Add($"{tens}-{GetUnits(units, gender)}");
                }
            }
        }

        /// <summary>
        /// Gets the tens representation of a number in French.
        /// </summary>
        /// <param name="tens">The tens value to convert.</param>
        /// <returns>The French word representation of the tens.</returns>
        protected virtual string GetTens(long tens) =>
            TensMap[tens];
    }
}
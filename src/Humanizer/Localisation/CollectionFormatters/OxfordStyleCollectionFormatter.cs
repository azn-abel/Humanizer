namespace Humanizer
{
    /// <summary>
    /// Provides formatting for collections in Oxford style.
    /// </summary>
    class OxfordStyleCollectionFormatter : DefaultCollectionFormatter
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="OxfordStyleCollectionFormatter"/> class.
        /// </summary>
        public OxfordStyleCollectionFormatter() : base("and") { }

        /// <summary>
        /// Gets the format string for the conjunction based on the number of items.
        /// </summary>
        /// <param name="itemCount">The number of items in the collection.</param>
        /// <returns>
        /// A format string that specifies how to join the items in the collection.
        /// </returns>
        protected override string GetConjunctionFormatString(int itemCount)
        {
            return itemCount > 2 ? "{0}, {1} {2}" : "{0} {1} {2}";
        }
    }
}
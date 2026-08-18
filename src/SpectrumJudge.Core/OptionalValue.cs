namespace SpectrumJudge.Core
{
    public sealed class OptionalValue<T>
    {
        private static readonly OptionalValue<T> UnsetInstance =
            new OptionalValue<T>(false, default(T));

        public static OptionalValue<T> Unset => UnsetInstance;

        public bool IsSet { get; }
        public T Value { get; }

        private OptionalValue(bool isSet, T value)
        {
            IsSet = isSet;
            Value = value;
        }

        public static OptionalValue<T> Set(T value)
        {
            return new OptionalValue<T>(true, value);
        }
    }
}

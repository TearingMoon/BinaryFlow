using System;

namespace BinaryFlow
{
    public static class FormatterRegistry<T>
    {
        private static volatile IBinaryFormatter<T>? formatter;

        public static void Register(IBinaryFormatter<T> value)
        {
            formatter = value ?? throw new ArgumentNullException(nameof(value));
        }

        public static IBinaryFormatter<T> Get()
        {
            return formatter
                ?? throw new InvalidOperationException(
                    $"No formatter registered for {typeof(T).FullName}"
                );
        }
    }
}

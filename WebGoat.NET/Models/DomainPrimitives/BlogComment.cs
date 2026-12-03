using System;
using System.Text.RegularExpressions;

namespace WebGoat.NET.DomainPrimitives
{
    public class BlogComment
    {
        public const int MaxInputLength = 500;

        // Allowlist: bogstaver (inkl. æøå), tal, mellemrum og almindelig tegnsætning.
        // Tegn som < > & = ` { } [ ] er ikke tilladt, så kommentaren ikke kan indeholde HTML eller kode.
        private static readonly Regex AllowedCharacters = new(@"^[\p{L}\p{N}\s.,!?:;'""()\-+/@%]+$");

        public string Value { get; }

        public BlogComment(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Kommentaren må ikke være tom.", nameof(value));
            }

            var trimmed = value.Trim();

            if (trimmed.Length > MaxInputLength)
            {
                throw new ArgumentException($"Kommentaren må højst være {MaxInputLength} tegn.", nameof(value));
            }

            if (!AllowedCharacters.IsMatch(trimmed))
            {
                throw new ArgumentException("Kommentaren indeholder ikke-tilladte tegn.", nameof(value));
            }

            Value = trimmed;
        }

        public override string ToString() => Value;
    }
}

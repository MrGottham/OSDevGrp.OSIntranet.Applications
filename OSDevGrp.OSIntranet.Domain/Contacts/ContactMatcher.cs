using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using OSDevGrp.OSIntranet.Core;

namespace OSDevGrp.OSIntranet.Domain.Contacts
{
    internal static class ContactMatcher
    {
        private const int MinimumLettersForTypoTolerance = 4;

        internal static bool IsNameMatch(string searchFor, string displayName)
        {
            NullGuard.NotNullOrWhiteSpace(searchFor, nameof(searchFor))
                .NotNullOrWhiteSpace(displayName, nameof(displayName));

            string query = Normalize(searchFor);
            string name = Normalize(displayName);

            if (name.Contains(query, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            if (IsSingleWordEligibleForTypoTolerance(query, out Rune[] queryRunes) == false)
            {
                return false;
            }

            return GetNameWords(name).Any(word => CountLetters(word) >= MinimumLettersForTypoTolerance &&
                                                  IsWithinOneEdit(queryRunes, ToUpperInvariant(word)));
        }

        internal static bool IsEmailMatch(string searchFor, string mailAddress)
        {
            NullGuard.NotNullOrWhiteSpace(searchFor, nameof(searchFor))
                .NotNullOrWhiteSpace(mailAddress, nameof(mailAddress));

            return mailAddress.Contains(searchFor.Trim(), StringComparison.OrdinalIgnoreCase);
        }

        internal static bool IsPhoneMatch(string searchFor, string phone)
        {
            NullGuard.NotNullOrWhiteSpace(searchFor, nameof(searchFor))
                .NotNullOrWhiteSpace(phone, nameof(phone));

            if (TryGetPhoneDigits(searchFor, out string queryDigits) == false || TryGetPhoneDigits(phone, out string phoneDigits) == false)
            {
                return false;
            }

            return phoneDigits.Contains(queryDigits, StringComparison.Ordinal);
        }

        private static string Normalize(string value)
        {
            return value.Trim().Normalize(NormalizationForm.FormC);
        }

        private static bool IsSingleWordEligibleForTypoTolerance(string query, out Rune[] queryRunes)
        {
            queryRunes = null;

            if (query.EnumerateRunes().All(IsWordRune) == false || GetNameWords(query).Count() != 1 || CountLetters(query) < MinimumLettersForTypoTolerance)
            {
                return false;
            }

            queryRunes = ToUpperInvariant(query);

            return true;
        }

        private static IEnumerable<string> GetNameWords(string value)
        {
            StringBuilder word = new StringBuilder();

            foreach (Rune rune in value.EnumerateRunes())
            {
                if (IsWordRune(rune))
                {
                    word.Append(rune.ToString());
                    continue;
                }

                if (word.Length > 0)
                {
                    yield return word.ToString();
                    word.Clear();
                }
            }

            if (word.Length > 0)
            {
                yield return word.ToString();
            }
        }

        private static bool IsWordRune(Rune rune)
        {
            return Rune.IsLetter(rune) || IsCombiningMark(rune);
        }

        private static bool IsCombiningMark(Rune rune)
        {
            UnicodeCategory category = Rune.GetUnicodeCategory(rune);

            return category is UnicodeCategory.NonSpacingMark or UnicodeCategory.SpacingCombiningMark or UnicodeCategory.EnclosingMark;
        }

        private static int CountLetters(string value)
        {
            return value.EnumerateRunes().Count(Rune.IsLetter);
        }

        private static Rune[] ToUpperInvariant(string value)
        {
            return value.EnumerateRunes().Select(Rune.ToUpperInvariant).ToArray();
        }

        private static bool IsWithinOneEdit(Rune[] source, Rune[] target)
        {
            int lengthDifference = source.Length - target.Length;

            return lengthDifference switch
            {
                0 => IsWithinOneSubstitutionOrSwap(source, target),
                1 => IsWithinOneDeletion(source, target),
                -1 => IsWithinOneDeletion(target, source),
                _ => false
            };
        }

        private static bool IsWithinOneSubstitutionOrSwap(Rune[] source, Rune[] target)
        {
            int firstDifference = -1;
            for (int index = 0; index < source.Length; index++)
            {
                if (source[index] == target[index])
                {
                    continue;
                }

                if (firstDifference < 0)
                {
                    firstDifference = index;
                    continue;
                }

                return index == firstDifference + 1 &&
                       source[firstDifference] == target[index] &&
                       source[index] == target[firstDifference] &&
                       source.Skip(index + 1).SequenceEqual(target.Skip(index + 1));
            }

            return true;
        }

        private static bool IsWithinOneDeletion(Rune[] longer, Rune[] shorter)
        {
            int index = 0;
            while (index < shorter.Length && longer[index] == shorter[index])
            {
                index++;
            }

            return longer.Skip(index + 1).SequenceEqual(shorter.Skip(index));
        }

        private static bool TryGetPhoneDigits(string value, out string digits)
        {
            digits = null;

            string trimmed = value.Trim();
            if (trimmed.StartsWith('+'))
            {
                trimmed = trimmed[1..];
            }

            StringBuilder digitBuilder = new StringBuilder();
            foreach (Rune rune in trimmed.EnumerateRunes())
            {
                if (Rune.IsWhiteSpace(rune) || rune.Value is '(' or ')' or '-')
                {
                    continue;
                }

                if (rune.Value is >= '0' and <= '9')
                {
                    digitBuilder.Append((char) rune.Value);
                    continue;
                }

                return false;
            }

            if (digitBuilder.Length == 0)
            {
                return false;
            }

            digits = digitBuilder.ToString();

            return true;
        }
    }
}
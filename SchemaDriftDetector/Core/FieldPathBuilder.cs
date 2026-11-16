using System.Text;

namespace SchemaDriftDetector.Core
{
    public static class FieldPathBuilder
    {
        public const string Root = "$";
        public static string Child(string parentPath, string propertyName)
        {
            ArgumentNullException.ThrowIfNull(parentPath);
            ArgumentNullException.ThrowIfNull(propertyName);

            return IsPlainIdentifier(propertyName)
                ? string.Concat(parentPath, ".", propertyName)
                : string.Concat(parentPath, "['", Escape(propertyName), "']");
        }

        public static string ArrayElement(string arrayPath)
        {
            ArgumentNullException.ThrowIfNull(arrayPath);
            return arrayPath + "[]";
        }

        private static bool IsPlainIdentifier(string key)
        {
            if (key.Length == 0)
                return false;

            if (!IsAsciiLetter(key[0]) && key[0] != '_' && key[0] != '$')
                return false;

            for (var i = 1; i < key.Length; i++)
            {
                var c = key[i];
                if (!IsAsciiLetter(c) && !(c >= '0' && c <= '9') && c != '_' && c != '$')
                    return false;
            }

            return true;
        }

        private static bool IsAsciiLetter(char c)
            => (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z');

        private static string Escape(string key)
        {
            var sb = new StringBuilder(key.Length + 2);
            foreach (var c in key)
            {
                if (c == '\\' || c == '\'')
                    sb.Append('\\');
                sb.Append(c);
            }
            return sb.ToString();
        }
    }
}

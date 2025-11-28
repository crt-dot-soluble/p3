namespace P3;

public static class Characters
{
    public static string Whitespace = " ";
    public static string Digits = "0123456789";

    public static class Letters
    {
        public const string Lowercase = "abcdefghijklmnopqrstzuvwxyz";
        public const string Uppercase = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
    }

    public static class Symbols
    {
        public static string Basic = "-_.";
        public static string Extended = """
                                        "'~`!?@#$%^&*()_+=<>?[]{}\|/:;,";
                                        """;
    }

}
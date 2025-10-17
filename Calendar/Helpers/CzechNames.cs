namespace Calendar.Helpers
{
    public class CzechNames
    {
        public static string Sklonuj(string fullName)
        {
            var parts = fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0) return fullName;

            string firstName = parts[0];
            string lastName = parts.Length > 1 ? parts[1] : "";

            bool isFemale = IsFemale(firstName);

            string skloneneJmeno = SklonujKrestniJmeno(firstName, isFemale);
            string sklononePrijmeni = string.IsNullOrEmpty(lastName) ? "" : SklonujPrijmeni(lastName, isFemale);

            return string.IsNullOrEmpty(lastName) ? firstName : $"{skloneneJmeno} {sklononePrijmeni}";
        }

        private static string SklonujKrestniJmeno(string name, bool isFemale)
        {
            if (string.IsNullOrEmpty(name)) return name;

            if (isFemale)
            {
                if (name.EndsWith('a')) // Andrea
                    return name.Substring(0, name.Length - 1) + "ou";
                else if (name.EndsWith('e')) // Lucie
                    return name.Substring(0, name.Length - 1) + "í";

                return name; // Dagmar
            }

            return name switch
            {
                string n when n.EndsWith("el") => n.Substring(0, n.Length - 2) + "lem", // Pavel
                string n when n.EndsWith("o") => n + "m",   // Ivo
                _ => name + "em"
            };
        }

        private static string SklonujPrijmeni(string lastName, bool isFemale)
        {
            if (string.IsNullOrEmpty(lastName)) return lastName;

            if (isFemale)
            {
                if (lastName.EndsWith("ová"))
                    return lastName.Substring(0, lastName.Length - 1) + "ou";

                return lastName; // cizí příjmení
            }

            return lastName switch
            {
                string n when n.EndsWith("ák") => n.Substring(0, n.Length - 2) + "ákem",
                string n when n.EndsWith("ek") => n.Substring(0, n.Length - 2) + "kem",
                string n when n.EndsWith("ík") => n.Substring(0, n.Length - 2) + "íkem",
                string n when n.EndsWith("ec") => n.Substring(0, n.Length - 2) + "cem",
                string n when n.EndsWith("el") => n.Substring(0, n.Length - 2) + "lem",
                string n when n.EndsWith("l") || n.EndsWith("n") || n.EndsWith("r") || n.EndsWith("š") => n + "em",
                string n when n.EndsWith("a") || n.EndsWith("o") || n.EndsWith("i") || n.EndsWith("y") || n.EndsWith("é") || n.EndsWith("ě")
                    => n,  // cizí příjmení
                _ => lastName + "em"
            };
        }

        private static bool IsFemale(string name)
        {
            if (name.EndsWith("a") || name.EndsWith("e")) return true;

            string[] femaleNamesNotEndingWithA = { "Dagmar" };
            if (femaleNamesNotEndingWithA.Contains(name, StringComparer.OrdinalIgnoreCase))
                return true;

            return false;
        }
    }
}

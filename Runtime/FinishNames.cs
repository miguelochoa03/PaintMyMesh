using UnityEngine;

namespace PaintMyMesh
{
    /// <summary>Reads an imported slot name and picks the finish that name already means.</summary>
    public static class FinishNames
    {
        public static string Read(Material material, int index)
        {
            if (material == null)
                return "Slot " + (index + 1);

            string name = material.name;
            const string instance = " (Instance)";
            if (name.EndsWith(instance))
                name = name.Substring(0, name.Length - instance.Length);
            return name.Trim();
        }

        public static FinishKind Guess(string slotName)
        {
            if (string.IsNullOrWhiteSpace(slotName))
                return FinishKind.None;

            // Whole tokens, so "eyebrow" stays off the eye finish and "Skin.001" still counts as skin.
            string[] tokens = slotName.ToLowerInvariant().Split(new[] { ' ', '_', '-', '.' }, System.StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < tokens.Length; i++)
            {
                FinishKind kind = FromToken(tokens[i]);
                if (kind != FinishKind.None)
                    return kind;
            }

            return FinishKind.None;
        }

        static FinishKind FromToken(string token)
        {
            switch (token)
            {
                case "skin":
                case "body":
                case "flesh":
                    return FinishKind.Skin;
                case "eye":
                case "eyes":
                case "eyeball":
                case "iris":
                    return FinishKind.Eyes;
                case "mouth":
                case "lip":
                case "lips":
                case "teeth":
                case "tooth":
                case "tongue":
                case "gum":
                case "gums":
                    return FinishKind.Mouth;
                case "cloth":
                case "clothes":
                case "clothing":
                case "fabric":
                case "shirt":
                case "pants":
                case "trousers":
                    return FinishKind.Cloth;
                case "metal":
                case "iron":
                case "steel":
                case "gold":
                case "silver":
                case "brass":
                case "copper":
                    return FinishKind.Metal;
                default:
                    return FinishKind.None;
            }
        }
    }
}

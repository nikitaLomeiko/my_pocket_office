namespace PocketCompany.Business
{
    public sealed class PlayerProfile
    {
        public PlayerProfile(string name, string companyName, string avatarName)
        {
            Name = name;
            CompanyName = companyName;
            AvatarName = avatarName;
        }

        public string Name { get; private set; }

        public bool TryRenameOwner(string name)
        {
            var trimmed = (name ?? string.Empty).Trim();

            if (trimmed.Length == 0 || trimmed.Length > Company.MaxOwnerNameLength)
            {
                return false;
            }

            Name = trimmed;
            return true;
        }

        public const int MaxCompanyNameLength = 24;

        public string CompanyName { get; private set; }

        public string AvatarName { get; private set; }

        public void ChangeAvatar(string avatarName)
        {
            if (!string.IsNullOrEmpty(avatarName))
            {
                AvatarName = avatarName;
            }
        }

        public bool TryRename(string companyName)
        {
            var trimmed = (companyName ?? string.Empty).Trim();

            if (trimmed.Length == 0 || trimmed.Length > MaxCompanyNameLength)
            {
                return false;
            }

            CompanyName = trimmed;
            return true;
        }

        public static PlayerProfile Placeholder()
        {
            return new PlayerProfile("Alex Morgan", "Pocket Studio", "avatar_boss");
        }
    }
}

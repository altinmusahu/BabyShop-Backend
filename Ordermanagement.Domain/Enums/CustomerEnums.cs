namespace BabyShop.Domain.Enums;

public enum UserRole
{
    Customer,
    Staff,
    Admin
}

public enum UserStatus
{
    Active,
    Suspended
}

public enum UserDocumentType
{
    PregnancyCertificate,
    BirthCertificate,
    Other
}

public enum UserDocumentStatus
{
    Pending,
    Approved,
    Rejected
}

public enum ExternalLoginProvider
{
    Google,
    Apple,
    Facebook
}

namespace BloomTalent.Domain.Entities.Identity
{
    /// <summary>
    /// Represents the roles a user can have, using a Flags (bitwise) approach for multi-role assignment.
    /// </summary>
    [Flags]
    public enum EUserRole : int
    {
        None = 0,
        Candidate = 1 << 0,  // 1
        Recruiter = 1 << 1,  // 2
        Examiner = 1 << 2,   // 4
        Admin = 1 << 3,      // 8
    }
}
